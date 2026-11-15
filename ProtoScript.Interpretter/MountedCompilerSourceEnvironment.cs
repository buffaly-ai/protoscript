using System.Runtime.CompilerServices;

namespace ProtoScript.Interpretter;

/// <summary>Proposed closed source graph for the Windows User POC. Not an OS sandbox.</summary>
public sealed class MountedCompilerSourceEnvironment : ICompilerSourceEnvironment
{
	private readonly HashSet<string> _sharedFiles;
	private readonly Dictionary<string, byte[]> _sharedSnapshots = new(StringComparer.OrdinalIgnoreCase);
	private readonly string[] _privateRoots;
	private readonly HashSet<string> _privateFiles;
	private readonly Dictionary<(string Source, string Include), string> _mounts;
	private readonly Func<IDisposable> _acquireReadScope;
	private int _activationInvalid;
	private readonly ConditionalWeakTable<ProtoScript.File, SourceIdentity> _parsed = new();
	private readonly ConditionalWeakTable<ProtoScript.PrototypeDefinition, SourceIdentity> _definitions = new();
	private static readonly object ParseLock = new();
	private sealed record SourceIdentity(string Path, bool Shared);

	// The host supplies exact immutable shared files, private roots and entry include mounts.
	public MountedCompilerSourceEnvironment(IEnumerable<string> sharedFiles, IEnumerable<string> privateRoots,
		IEnumerable<(string Source, string Include, string Target)> mounts, Func<IDisposable> acquireReadScope,
		IEnumerable<string>? privateFiles = null)
	{
		_acquireReadScope = acquireReadScope ?? throw new ArgumentNullException(nameof(acquireReadScope));
		if (!OperatingSystem.IsWindows()) throw new PlatformNotSupportedException("This source environment is the Windows POC.");
		_sharedFiles = new HashSet<string>(sharedFiles.Select(Absolute), StringComparer.OrdinalIgnoreCase);
		_privateRoots = privateRoots.Select(Absolute).ToArray();
		_privateFiles = new HashSet<string>((privateFiles ?? Array.Empty<string>()).Select(Absolute), StringComparer.OrdinalIgnoreCase);
		if (_privateFiles.Overlaps(_sharedFiles)) throw new ArgumentException("Shared and private source overlap.");
		if (_privateRoots.Length == 0) throw new ArgumentException("Private source roots are required.");
		foreach (string root in _privateRoots) RejectLinks(root);
		foreach (string shared in _sharedFiles)
		{
			if (_privateRoots.Any(root => Within(shared, root))) throw new ArgumentException("Shared and private source overlap.");
			RejectLinks(shared);
			_sharedSnapshots.Add(shared, System.IO.File.ReadAllBytes(shared));
		}
		_mounts = new Dictionary<(string, string), string>();
		foreach (var mount in mounts)
		{
			string source = Absolute(mount.Source);
			if (!_sharedFiles.Contains(source)) throw new ArgumentException("Only shared entry source can declare a mount.");
			_mounts.Add((source.ToUpperInvariant(), mount.Include), RequireReadable(mount.Target));
		}
	}

	public IDisposable AcquireReadScope()
	{
		RequireValidActivation();
		return _acquireReadScope();
	}
	public void RequireValidActivation()
	{
		if (Volatile.Read(ref _activationInvalid) != 0)
			throw new EnvironmentQuarantinedException();
	}
	public void InvalidateActivation() => Interlocked.Exchange(ref _activationInvalid, 1);

	// Read only after checking the complete physical path. Files.Parse never reads a .pts.json sidecar.
	public ProtoScript.File Parse(string path)
	{
		string resolved = RequireReadable(path);
		if (!resolved.EndsWith(".pts", StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("User compilation requires .pts source.");
		ProtoScript.File file;
		lock (ParseLock)
		{
			string? previous = ProtoScript.Parsers.Files.CurrentFile;
			try
			{
				if (_sharedSnapshots.TryGetValue(resolved, out byte[]? bytes))
				{
					ProtoScript.Parsers.Files.CurrentFile = resolved;
					using var reader = new StreamReader(new MemoryStream(bytes), detectEncodingFromByteOrderMarks: true);
					file = ProtoScript.Parsers.Files.ParseFileContents(reader.ReadToEnd(), logParsingErrors: false);
					file.Info = new FileInfo(resolved);
				}
				else file = ProtoScript.Parsers.Files.Parse(resolved);
			}
			finally { ProtoScript.Parsers.Files.CurrentFile = previous; }
		}
		_parsed.Add(file, new SourceIdentity(resolved, _sharedFiles.Contains(resolved)));
		ValidateCompilationUnit(file);
		RegisterDefinitions(AllDefinitions(file), new SourceIdentity(resolved, _sharedFiles.Contains(resolved)));
		return file;
	}

	// Defensive copy of the same immutable bytes used for every shared parse in this environment.
	public byte[] GetSharedSourceSnapshot(string path) => _sharedSnapshots.TryGetValue(RequireReadable(path), out byte[]? bytes)
		? (byte[])bytes.Clone() : throw new InvalidOperationException("Source is not shared.");

	public ProtoScript.File ParseCandidate(string privatePath, string source)
	{
		string resolved = RequireReadable(privatePath);
		if (_sharedFiles.Contains(resolved) || !resolved.EndsWith(".pts", StringComparison.OrdinalIgnoreCase))
			throw new InvalidOperationException("A candidate must belong to private .pts source.");
		ProtoScript.File file;
		lock (ParseLock)
		{
			string? previous = ProtoScript.Parsers.Files.CurrentFile;
			try
			{
				ProtoScript.Parsers.Files.CurrentFile = resolved;
				file = ProtoScript.Parsers.Files.ParseFileContents(source, logParsingErrors: false);
				file.Info = new FileInfo(resolved);
			}
			finally { ProtoScript.Parsers.Files.CurrentFile = previous; }
		}
		_parsed.Add(file, new SourceIdentity(resolved, false));
		ValidateCompilationUnit(file);
		RegisterDefinitions(AllDefinitions(file), new SourceIdentity(resolved, false));
		return file;
	}

	private static IEnumerable<ProtoScript.PrototypeDefinition> AllDefinitions(ProtoScript.File file) =>
		file.PrototypeDefinitions.Concat(file.Namespaces.SelectMany(ns => ns.PrototypeDefinitions));

	private void RegisterDefinitions(IEnumerable<ProtoScript.PrototypeDefinition> definitions, SourceIdentity identity)
	{
		foreach (var definition in definitions)
		{
			_definitions.Add(definition, identity);
			RegisterDefinitions(definition.PrototypeDefinitions, identity);
		}
	}

	public string GetDefinitionSource(ProtoScript.PrototypeDefinition definition)
	{
		if (!_definitions.TryGetValue(definition, out SourceIdentity? identity))
			throw new InvalidOperationException("Definition was not parsed by this source environment.");
		return identity.Path;
	}

	// Shared-to-private entry mounting is supplied by the host, not by a prototype field.
	public string ResolveInclude(string sourcePath, string includePath)
	{
		string source = RequireReadable(sourcePath);
		if (_mounts.TryGetValue((source.ToUpperInvariant(), includePath), out string? mounted)) return RequireReadable(mounted);
		RejectAmbiguousPath(includePath);
		string target = Path.IsPathFullyQualified(includePath) ? includePath : Path.Combine(Path.GetDirectoryName(source)!, includePath);
		string resolved = RequireReadable(target);
		if (_sharedFiles.Contains(source) && !_sharedFiles.Contains(resolved))
			throw new InvalidOperationException("Shared source may include private source only through an explicit environment mount.");
		return resolved;
	}

	// Do not recursively enumerate through junctions and then filter their children afterward.
	public IReadOnlyList<string> EnumerateIncludes(string sourcePath, string pattern, bool recursive)
	{
		string source = RequireReadable(sourcePath);
		if (pattern.IndexOfAny(new[] { '/', '\\', ':' }) >= 0 || pattern is "." or "..")
			throw new InvalidOperationException("A User wildcard include must be a filename pattern.");
		string directory = Path.GetDirectoryName(source)!;
		if (!_privateRoots.Any(root => Within(directory, root)))
			throw new InvalidOperationException("Shared source uses exact includes, not directory enumeration.");
		var result = new List<string>();
		void Visit(string current)
		{
			RejectLinks(current);
			foreach (string file in Directory.EnumerateFiles(current, pattern, SearchOption.TopDirectoryOnly))
				result.Add(RequireReadable(file));
			if (recursive)
				foreach (string child in Directory.EnumerateDirectories(current)) { RejectLinks(child); Visit(child); }
		}
		Visit(directory);
		return result;
	}

	// Foreign ASTs and precompiled inputs cannot supply a forged source ownership flag.
	public void ValidateCompilationUnit(ProtoScript.File file)
	{
		if (file.IsPrecompiled || !_parsed.TryGetValue(file, out SourceIdentity? identity) ||
			!string.Equals(file.Info?.FullName, identity.Path, StringComparison.OrdinalIgnoreCase))
			throw new InvalidOperationException("Compilation unit was not parsed by this source environment.");
		RequireReadable(identity.Path);
		if (!identity.Shared && (file.References.Count != 0 || file.Imports.Count != 0 ||
			file.Statements.Concat(file.Namespaces.SelectMany(ns => ns.Statements)).OfType<ProtoScript.VariableDeclaration>().Any(x => x.IsExternal) ||
			HasExternalPrototype(AllDefinitions(file))))
			throw new InvalidOperationException("Private source cannot declare reference, import or extern.");
	}

	private static bool HasExternalPrototype(IEnumerable<ProtoScript.PrototypeDefinition> definitions) =>
		definitions.Any(definition => definition.IsExternal || HasExternalPrototype(definition.PrototypeDefinitions));

	public bool IsEnvironmentSource(string path) => _sharedFiles.Contains(RequireReadable(path));

	private string RequireReadable(string path)
	{
		string absolute = Absolute(path);
		if (!_sharedFiles.Contains(absolute) && !_privateFiles.Contains(absolute) && !_privateRoots.Any(root => Within(absolute, root)))
			throw new InvalidOperationException("Source is outside the selected environment.");
		RejectLinks(absolute);
		return absolute;
	}

	private static bool Within(string path, string root) => string.Equals(path, root, StringComparison.OrdinalIgnoreCase) ||
		path.StartsWith(root.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);

	private static string Absolute(string path)
	{
		RejectAmbiguousPath(path);
		if (!Path.IsPathFullyQualified(path)) throw new ArgumentException("Host source paths must be absolute.");
		return Path.GetFullPath(path).TrimEnd(Path.DirectorySeparatorChar);
	}

	private static void RejectAmbiguousPath(string path)
	{
		if (string.IsNullOrWhiteSpace(path) || path.StartsWith("\\\\", StringComparison.Ordinal) || path.StartsWith("//", StringComparison.Ordinal) ||
			(Path.IsPathRooted(path) && !Path.IsPathFullyQualified(path)))
			throw new ArgumentException("Invalid source path.");
		string remainder = Path.IsPathFullyQualified(path) ? path[Path.GetPathRoot(path)!.Length..] : path;
		if (remainder.Contains(':') || remainder.Split(new[] { '/', '\\' }).Any(part => part.EndsWith(' ') || (part.EndsWith('.') && part is not "." and not "..")))
			throw new ArgumentException("Ambiguous source path or alternate data stream.");
		foreach (string part in remainder.Split(new[] { '/', '\\' }))
		{
			string stem = part.Split('.')[0];
			if (stem.Equals("CON", StringComparison.OrdinalIgnoreCase) || stem.Equals("PRN", StringComparison.OrdinalIgnoreCase) ||
				stem.Equals("AUX", StringComparison.OrdinalIgnoreCase) || stem.Equals("NUL", StringComparison.OrdinalIgnoreCase) ||
				stem.Equals("CONIN$", StringComparison.OrdinalIgnoreCase) || stem.Equals("CONOUT$", StringComparison.OrdinalIgnoreCase) ||
				(stem.Length == 4 && (stem.StartsWith("COM", StringComparison.OrdinalIgnoreCase) || stem.StartsWith("LPT", StringComparison.OrdinalIgnoreCase)) &&
					"123456789\u00b9\u00b2\u00b3".Contains(stem[3])))
				throw new ArgumentException("Source paths cannot name a Windows device.");
		}
	}

	private static void RejectLinks(string path)
	{
		for (string? current = path; current != null; current = Path.GetDirectoryName(current))
		{
			try
			{
				if ((System.IO.File.GetAttributes(current) & FileAttributes.ReparsePoint) != 0)
					throw new InvalidOperationException("Source paths cannot traverse a reparse point.");
			}
			catch (FileNotFoundException) { }
			catch (DirectoryNotFoundException) { }
		}
	}
}

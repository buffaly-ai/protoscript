namespace ProtoScript.Interpretter;

/// <summary>A private module rejected by isolated compiler validation before live publication.</summary>
public sealed class PrivateModuleAdmissionException : InvalidOperationException
{
	public string ModulePath { get; }

	// This receipt is emitted only by the compiler's pre-publication admission boundary.
	internal PrivateModuleAdmissionException(string modulePath, string diagnostic, Exception? inner = null)
		: base("Private module is unavailable in this environment: " + modulePath + ". " + diagnostic, inner)
	{
		ModulePath = modulePath;
	}
}

/// <summary>A failed live source activation ends the current User invocation.</summary>
public sealed class EnvironmentQuarantinedException : InvalidOperationException
{
	public EnvironmentQuarantinedException() : base("User environment activation failed; replace the worker before further execution.") { }
}

/// <summary>Host-owned source composition, not a ProtoScript tool policy.</summary>
/// <remarks>Implementations validate before reading or enumerating. Null on Compiler preserves Root behavior.</remarks>
public interface ICompilerSourceEnvironment
{
	// Hold one synchronous lease over the full source graph read, not one per file.
	IDisposable AcquireReadScope();
	// Unexpected live activation failure invalidates this process-local environment, not its durable source.
	void InvalidateActivation();
	// Invocation validity without holding the source publication lease.
	void RequireValidActivation();
	// Parse source only; never accept a precompiled File. Ownership is kept outside the AST.
	ProtoScript.File Parse(string path);
	// Host authoring validates replacement bytes without writing the destination first.
	ProtoScript.File ParseCandidate(string privatePath, string source);
	// Resolve includes before opening a target. Exact shared source closure and private mounts only.
	string ResolveInclude(string sourcePath, string includePath);
	// Enumerate only the mounted subtree, rejecting reparse-point traversal before enumeration.
	IReadOnlyList<string> EnumerateIncludes(string sourcePath, string pattern, bool recursive);
	// Reject unknown paths and precompiled inputs; classify from host-owned physical provenance.
	void ValidateCompilationUnit(ProtoScript.File file);
	// Definition provenance is registered by parsing, never inferred from a mutable Info.File string.
	string GetDefinitionSource(ProtoScript.PrototypeDefinition definition);
	// True only for environment-supplied source, never a caller-provided trust flag.
	bool IsEnvironmentSource(string path);
}

using Ontology;

namespace ProtoScript.Interpretter;

// Compiler-owned declaration identity, never a mutable Prototype.Data field.
public sealed record CompiledDeclarationSource(string Name, string Path, bool Shared);

public sealed class CompiledDeclarationRegistry
{
	private readonly Dictionary<Prototype, CompiledDeclarationSource> _sources = new(ReferenceEqualityComparer.Instance);

	internal void Register(Prototype prototype, string name, string path, bool shared)
	{
		var source = new CompiledDeclarationSource(name, path, shared);
		if (_sources.TryGetValue(prototype, out var existing) && existing != source)
			throw new InvalidOperationException("A declaration cannot change source ownership.");
		_sources[prototype] = source;
	}

	// Returning provenance to trusted CLR code does not expose it to ProtoScript bindings.
	public CompiledDeclarationSource Resolve(Prototype prototype)
	{
		if (!_sources.TryGetValue(prototype, out var source) ||
			!string.Equals(prototype.PrototypeName, source.Name, StringComparison.Ordinal))
			throw new InvalidOperationException("Prototype is not an unchanged declaration of this environment.");
		return source;
	}
}

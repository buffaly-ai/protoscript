using Ontology;
using ProtoScript.Interpretter;
using ProtoScript.Interpretter.RuntimeInfo;
using ProtoScript.Parsers;
using System.Text.Json;

namespace ProtoScript.Tests;

[TestClass]
public sealed class CandidateCompilationArenaTests
{
	// Real compiler arena must borrow live metadata without publishing candidate state or corrupting later ordinary compiles.
	[TestMethod]
	public void CreateAugmentGenericActionAndRejectedMethod_DoNotMutateLiveState()
	{
		var compiler = new Compiler(); compiler.Initialize();
		compiler.Symbols.InsertSymbol("ProbeList", new DotNetTypeInfo(typeof(List<>)));
		compiler.Compile(PrototypeDefinitions.Parse("prototype ArenaParent { String Text; }"));
		compiler.Compile(PrototypeDefinitions.Parse("partial prototype ArenaTarget : ArenaParent { function Existing() : string { return @\"stable\"; } }"));
		var parent = (PrototypeTypeInfo)compiler.Symbols.GetGlobalScope().GetSymbol("ArenaParent");
		var target = (PrototypeTypeInfo)compiler.Symbols.GetGlobalScope().GetSymbol("ArenaTarget");
		string Snapshot(PrototypeTypeInfo info) => JsonSerializer.Serialize(new {
			Data = info.Prototype.Data.Select(p => new { p.Key, Type = p.Value?.GetType().FullName, Value = p.Value?.ToString() }).OrderBy(p => p.Key).ToArray(),
			Properties = info.Prototype.NormalProperties.Select(p => new { p.Key, Value = p.Value?.PrototypeName }).OrderBy(p => p.Key).ToArray(),
			Parents = info.Prototype.GetTypeOfs().ToArray()
		});
		int SymbolCount() { int count = 0; foreach (var symbol in compiler.Symbols.GetGlobalScope()) count++; return count; }
		string parentBefore = Snapshot(parent), targetBefore = Snapshot(target);
		int symbols = SymbolCount(), stack = compiler.Symbols.GlobalStack.Count, diagnostics = compiler.Diagnostics.Count, ontology = TemporaryPrototypes.GetCount();
		var original = (FunctionRuntimeInfo)target.Scope.GetSymbol("Existing");
		var body = original.Statements;
		string[] candidates = {
			"prototype ArenaNew : ArenaParent { String Note; init { Note = @\"literal \\\\s\"; } }",
			"partial prototype ArenaTarget { String Added; init { Added = @\"literal\"; } }",
			"prototype ArenaAction { function Execute() : int { ProbeList<string> items = new ProbeList<string>(); items.Add(@\"one\"); return items.Count; } }",
			"partial prototype ArenaTarget { function Existing() : string { return MissingArenaSymbol; } }"
		};
		for (int i = 0; i < candidates.Length; i++)
		{
			bool valid = compiler.ValidateDefinitionWithoutPublication(PrototypeDefinitions.Parse(candidates[i]), out var local);
			Assert.AreEqual(i != 3, valid, string.Join("; ", local.Select(d => d.ToString())));
			Assert.AreEqual(parentBefore, Snapshot(parent)); Assert.AreEqual(targetBefore, Snapshot(target));
			Assert.AreEqual(symbols, SymbolCount()); Assert.AreEqual(stack, compiler.Symbols.GlobalStack.Count);
			Assert.AreEqual(diagnostics, compiler.Diagnostics.Count); Assert.AreEqual(ontology, TemporaryPrototypes.GetCount());
			Assert.AreSame(original, target.Scope.GetSymbol("Existing")); Assert.AreSame(body, original.Statements);
			Assert.AreEqual(typeof(List<>), ((DotNetTypeInfo)compiler.Symbols.GetGlobalScope().GetSymbol("ProbeList")).Type);
		}
		compiler.Compile(PrototypeDefinitions.Parse("prototype ArenaOrdinary { function Execute() : string { return @\"ordinary\"; } }"));
		Assert.AreEqual(diagnostics, compiler.Diagnostics.Count);
		Assert.IsTrue(compiler.Symbols.GetGlobalScope().TryGetSymbol("ArenaOrdinary", out _));
	}
}

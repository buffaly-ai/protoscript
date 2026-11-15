// Compiler-owned nonpublishing validation arena for critic candidates.
using Ontology;
using ProtoScript.Interpretter.RuntimeInfo;
using ProtoScript.Interpretter.Symbols;
using System.Collections.Concurrent;

namespace ProtoScript.Interpretter;

// Candidate descriptors are not registered in Ontology. Borrowed symbols resolve read-only;
// writable namespace/class views are copied lazily. No runtime snapshot or rollback exists.
public sealed class CandidateCompilationArena
{
    private readonly Dictionary<Scope,Scope> _scopes=new(ReferenceEqualityComparer.Instance);
    private readonly Dictionary<object,object> _bindings=new(ReferenceEqualityComparer.Instance);
    private readonly Dictionary<string,CandidatePrototype> _candidates=new(StringComparer.Ordinal);
    private int _nextId=int.MinValue;
    public SymbolTable Symbols { get; }
    public CandidateCompilationArena(SymbolTable live)
    {
        Symbols=live.CreateCandidateView(BorrowScope);
        Symbols.CandidateArena=this;
    }
    public Compiled.PrototypeDeclaration DeclareDefinition(PrototypeDefinition definition,Compiler compiler)
    {
        compiler.ValidateDefinitionOwnership(definition);
        string name=definition.PrototypeName.TypeName;
        PrototypeTypeInfo? previous=Symbols.GetGlobalScope().GetSymbol(name) as PrototypeTypeInfo;
        object? occupied=Symbols.GetGlobalScope().GetSymbol(name);
        if(occupied!=null && previous==null) {
            compiler.AddDiagnostic("Prototype already exists as another type: "+name,definition,null);
            return null!;
        }
        if(previous!=null && !definition.IsPartial &&
            (previous.Prototype.Data.TryGetValue("IsPartial",out object flag) && flag as bool? != true)) {
            compiler.AddDiagnostic("Prototype already exists: "+name,definition,null);
            return null!;
        }
        if(definition.IsExternal && !Compiling.PrototypeCompiler.EnableDatabase) {
            compiler.AddDiagnostic("External prototypes are not supported when the database is disabled",definition,null);
            return null!;
        }
        Prototype candidate=Declare(name,previous?.Prototype);
        if(definition.IsPartial) candidate.Data["IsPartial"]=true;
        definition.ResolvedPrototype=candidate;
        PrototypeTypeInfo info;
        if(previous==null) info=Compiling.PrototypeCompiler.InsertTemporaryPrototypeAsSymbol(candidate,Symbols);
        else {
            info=new PrototypeTypeInfo { Prototype=candidate, Index=previous.Index,
                Scope=previous.Scope, IsGeneric=previous.IsGeneric, Generic=previous.Generic,
                PrimaryParent=previous.PrimaryParent, Type=previous.Type };
            Symbols.GetGlobalScope().InsertSymbol(name,info);
            Symbols.GlobalStack[info.Index]=info;
            info.Scope.InsertSymbol("that",info);
            candidate.Data["TypeInfo"]=info;
        }
        if(definition.IsExternal) info.Type=typeof(Prototype);
        foreach(var element in definition.PrototypeName.ElementTypes) {
            var generic=new GenericTypeInfo(); generic.Index=info.Scope.Stack.Add(generic);
            info.Scope.InsertSymbol(element.TypeName,generic); info.IsGeneric=true;
        }
        if(definition.PrototypeDefinitions.Count>0) Compiling.PrototypeCompiler.DeclareNestedPrototypes(definition,compiler);
        return new Compiled.PrototypeDeclaration { PrototypeName=name, TypeInfo=info, Info=definition.Info };
    }
    private Scope BorrowScope(Scope live)
    {
        if(_scopes.TryGetValue(live,out var existing)) return existing;
        var view=new CandidateScope(live,Borrow);
        _scopes.Add(live,view);
        view.Parent=live.Parent==null ? null : BorrowScope(live.Parent);
        // Slots preserve imported indices. New slots exist only in this candidate view.
        foreach(object slot in live.Stack) view.Stack.Add(slot);
        return view;
    }
    private object Borrow(object value)
    {
        if(value==null) return null!;
        if(_bindings.TryGetValue(value,out var existing)) return existing;
        if(value is Compiled.Namespace ns) {
            var copy=new Compiled.Namespace { NamespaceName=ns.NamespaceName, Index=ns.Index, Type=ns.Type };
            _bindings.Add(value,copy);
            copy.Scope=BorrowScope(ns.Scope);
            copy.ParentNamespace=ns.ParentNamespace==null ? null : (Compiled.Namespace)Borrow(ns.ParentNamespace);
            return copy;
        }
        if(value is PrototypeTypeInfo info) {
            PrototypeTypeInfo copy=info is FieldTypeInfo field
                ? new FieldTypeInfo { FieldInfo=field.FieldInfo, Initializer=field.Initializer }
                : new PrototypeTypeInfo();
            _bindings.Add(value,copy);
            copy.Index=info.Index; copy.Type=info.Type; copy.Prototype=info.Prototype;
            copy.IsGeneric=info.IsGeneric; copy.PrimaryParent=info.PrimaryParent;
            copy.Scope=info.Scope==null ? null! : BorrowScope(info.Scope);
            copy.Generic=info.Generic==null ? null! : (PrototypeTypeInfo)Borrow(info.Generic);
            return copy;
        }
        // Existing functions are resolved, never compiled into. DeclareMethod creates fresh functions.
        // CLR metadata and existing scalar/value handles are borrowed; compilation never interprets them.
        return value;
    }
    public Prototype Declare(string name,Prototype? existing)
    {
        if(_candidates.TryGetValue(name,out var candidate)) return candidate;
        candidate=new CandidatePrototype(name,existing?.PrototypeID ?? _nextId++,existing);
        _candidates.Add(name,candidate);
        return candidate;
    }
    public bool IsCandidate(Prototype prototype) => prototype is CandidatePrototype;
    public Prototype Field(string owner,string fieldName)
        => Declare(owner+".Field."+fieldName,null);
    public void AddParent(Prototype child,Prototype parent)
    {
        if(child is not CandidatePrototype candidate)
            throw new InvalidOperationException("Validation attempted to mutate a borrowed prototype.");
        candidate.AddParent(parent);
    }
    public void AddNestedParent(Prototype child,int parentId)
    {
        if(child is not CandidatePrototype candidate)
            throw new InvalidOperationException("Validation attempted to mutate borrowed nesting.");
        candidate.NestedParentId=parentId;
    }
    public Prototype Resolve(int id)
        => _candidates.Values.FirstOrDefault(p=>p.PrototypeID==id) ?? Prototypes.GetPrototype(id);
    public Scope GenericScope(Scope source)
    {
        var scope=new Scope(source.ScopeType) { Name=source.Name, Parent=source };
        foreach(var pair in source) scope.InsertSymbol(pair.Key,Borrow(pair.Value));
        foreach(var slot in source.Stack) scope.Stack.Add(slot);
        return scope;
    }

    // Views are write-local, read-through. A generic method specialization writes this local dictionary.
    private sealed class CandidateScope:Scope
    {
        private readonly Scope _live;
        private readonly Func<object,object> _borrow;
        public CandidateScope(Scope live,Func<object,object> borrow):base(live.ScopeType)
        { _live=live; _borrow=borrow; Name=live.Name; }
        public override object? GetSymbol(string name)
        {
            if(base.TryGetSymbol(name,out var local)) return local;
            object? source=_live.GetSymbol(name);
            return source==null ? null : _borrow(source);
        }
        public override bool TryGetSymbol(string name,out object value)
        { value=GetSymbol(name)!; return value!=null; }
        public override bool TryGetSymbol<T>(string name,out T value)
        { value=GetSymbol(name) as T; return value!=null; }
        public override IEnumerator<KeyValuePair<string,object>> GetEnumerator()
        {
            var keys=new HashSet<string>(Symbols.Keys,StringComparer.Ordinal);
            foreach(var pair in Symbols) yield return pair;
            foreach(var pair in _live) if(keys.Add(pair.Key))
                yield return new(pair.Key,_borrow(pair.Value));
        }
    }
    private sealed class CandidatePrototype:Prototype
    {
        private readonly List<Prototype> _parents=new();
        public int NestedParentId;
        public CandidatePrototype(string name,int id,Prototype? existing)
        {
            PrototypeName=name; PrototypeID=id; IsMutable=true;
            if(existing==null) return;
            // Copy candidate-owned property/data bags only. No live field/property is assigned.
            foreach(var pair in existing.NormalProperties) Properties[pair.Key]=pair.Value;
            foreach(var pair in existing.Data) Data[pair.Key]=pair.Value;
            foreach(int parent in existing.GetTypeOfs()) _parents.Add(Prototypes.GetPrototype(parent));
        }
        public void AddParent(Prototype parent)
        {
            if(_parents.All(p=>p.PrototypeID!=parent.PrototypeID)) _parents.Add(parent);
        }
        public override List<int> GetTypeOfs()=>_parents.Select(p=>p.PrototypeID).ToList();
        public override IEnumerable<int> GetAllParents()
            => _parents.SelectMany(p=>new[]{p.PrototypeID}.Concat(p.GetAllParents())).Distinct().ToList();
        public override bool TypeOf(Prototype parent)
            => parent!=null && (PrototypeID==parent.PrototypeID ||
                _parents.Any(p=>p.PrototypeID==parent.PrototypeID || p.TypeOf(parent)));
        public override Prototype InsertTypeOf(int id)
            => throw new InvalidOperationException("Use candidate arena parent binding.");
        public override Prototype InsertNestedParent(int id)
            => throw new InvalidOperationException("Use candidate arena nesting.");
    }
}

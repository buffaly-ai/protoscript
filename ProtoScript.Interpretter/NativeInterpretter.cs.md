# NativeInterpretter.cs Change History

## Numeric Comparison Evaluation (2026-08-21)
- Broadened comparison evaluation from integer coercion to numeric coercion for CLR primitive numeric operands, including double and decimal score-threshold comparisons.
- Design Decision: runtime comparison semantics must match compiler acceptance so expressions like `topScore >= 0.5` execute directly instead of requiring callers to avoid non-integer thresholds.

## Return Type Coercion on External Invocation (2026-03-13)
- Added declared return-type coercion in the external `RunMethod(...)` invocation path used by `RunMethodAsObject(...)`.
- Design Decision: align external method execution with internal evaluation behavior so runtime return contracts (including `StringRef`) are enforced consistently.

## Narrowed External Coercion Scope (2026-03-13)
- Adjusted external `RunMethod(...)` coercion to convert only declared `StringRef` and `string` returns.
- Design Decision: preserve legacy non-string return behavior on this hot path while ensuring explicit string contracts cross the C# boundary correctly.

## Assignment Diagnostics for Annotation Invocation (2026-03-13)
- Improved function parameter assignment failures in `GetFunctionEvaluationScope2(...)` to include function name, parameter name/index, expected type, and actual value/type.
- Design Decision: annotation execution errors previously surfaced as generic `Cannot assign value`; richer diagnostics make malformed annotation usage immediately identifiable.

## Dotnet Initializer Application for Collection Entries (2026-04-15)
- Added runtime initializer application for compiled dotnet `new` instances: member initializers are assigned after construction, and collection initializer entries are applied by invoking instance `Add(...)`.
- Added explicit runtime failures when initializer application is invalid (for example, target type has no compatible `Add` method for a collection entry).
- Design Decision: execute initializer application in the interpreter after constructor activation to mirror C# initializer order while keeping failure diagnostics tied to parsing info.

## Dotnet Indexer Set Assignment Support (2026-04-15)
- Extended `EvaluateAsSet(Compiled.IndexOperator)` to resolve public instance dotnet indexer setters (single-parameter indexers) and return a runtime setter holder with converted key values.
- Extended `Evaluate(AssignmentOperator)` to apply assignments through the dotnet indexer setter holder using target-property type coercion.
- Design Decision: preserve existing prototype/indexed collection assignment behavior and add a focused dotnet branch for `obj[...]=...` assignments with explicit runtime diagnostics when no compatible setter exists.

## 2026-11-15 — Proposed Root/User POC (not applied)

Construct source/native authority with the compiler, reject private native declarations and out-of-mount source access, and preserve the unrestricted Root default. Shared declaration provenance is host-owned; failed private compilation must not grant new authority. User activation quarantine is checked at expression/statement and native dispatch boundaries; a dedicated exception bypasses script catches and finally blocks. Root has no validity hook and keeps ordinary exception behavior.

Affected declarations: NativeInterpretter declaration/caller composition. The associated source diff is the proposed implementation, not a delivered product change.

Validation: Clean base archive plus the v0.9 proposed patch passed16 isolated fixtures, hash-bound activation3, SidebarPersistedStatusTests9 and linked-source Web/Worker/UpgradeRunner builds (17/14/0 warnings; zero errors). Root compile-only differential:384 definitions,zero diagnostics,377 normalized unchanged and seven expected delegation changes. These are artifact projects with existing local dependency DLLs and fake repositories where stated; no SQL, installed worker/recycle, full profile suite or Root bridge execution. Later changes require a fresh validation receipt; these counts do not approve a later patch.


## 2026-11-15 — Implemented reviewed v0.13 compiler boundary

Applied the reviewed file-specific source changes above to the owning compiler repository. Source/native environments are paired and strict; private provenance and candidate closure cannot widen authority. Root retains its null-environment path. No tool-policy hook or constructor/initializer post-dispatch guard was added; the F10 runtime wrapper is owned by core integration.

Actual validation: supplied source/native fixture compiled exclusively from this integrated interpreter source passed 110 assertions. Real focused compiler tests passed 50, skipped 1 (configured OpsAgent case); full suite passed 250, failed the same 5 baseline cases, skipped 1. Baseline before implementation was 249 passed/5 failed/1 skipped. Failures are two CLI-validation assertions, same-identity shadow-load expectation and two Ontology ToJSON ABI TypeLoadExceptions. Initial integration exposed an eager file.Info dereference for Root in-memory extern ASTs; Compiler.DeclareExternalVariables now uses file.Info?.FullName, restoring all 11 affected existing tests. Existing external-object coverage protects that path. New lifecycle test covers catch, finally and nested-argument invalidation with one native call and zero later effects. This is compiler-only proof, not installed Root, runtime F10, database, worker or staging validation.

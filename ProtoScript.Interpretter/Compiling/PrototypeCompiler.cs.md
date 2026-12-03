# Prototype compiler history

## Compiler-owned nesting (2026-09-07)
DeclareNestedPrototypes links each successfully declared lexical child to its already-resolved enclosing prototype before inserting the local symbol. Generic temporary-prototype insertion no longer guesses ownership from names. No reverse scan or secondary index is required. Dotted top-level names are not lexical nesting; supported nested AST declarations remain linked. Tests cover recursion, wide declarations, lazy append, inheritance separation, reset/reload, explicit reparenting and clone behavior.

## Opt-in load timing (2026-09-07)
- BUFFALY_PROTOSCRIPT_LOAD_TIMING=1 enables per-compiler correlated project/include-parse/stage/file/prototype/lazy-append timing. Disabled by default; no changes to module discovery or execution order.
- Detail rows record only operations >=10ms, capped at100 per compiler. Stage totals include nested detail timings and must not be added to them. No source contents or credentials logged.

## 2026-11-06 - Proposed critic v4 change

- Affected entry points: DeclarePrototype, parent and nesting binding.
- Change and reason: Route candidate declaration/parent/nesting work to arena-owned descriptors; keep ordinary publication and ownership paths unchanged.
- Validation: design-only proposal; artifact-graph compile and focused runner receipts are linked in v4 validation-summary.json. No deployed/product acceptance execution is claimed; G01-G10 integration parameters remain implementation acceptance.

## 2026-11-06 — Applied implementation validation
- Implemented the file-specific change described above in owning source under the approved v4 task; proposal-only status is superseded for this implementation, not installed delivery.
- Compiler suite249pass/5existing failures/1skip vs baseline247pass/6fail/1skip. New actual arena test passes. Existing failures concern shared assembly/runtime dependencies; no new failing names. Staging/worker integration remains an explicit delivery gate.

## 2026-11-15 — Proposed Root/User POC (not applied)

Construct source/native authority with the compiler, reject private native declarations and out-of-mount source access, and preserve the unrestricted Root default. Shared declaration provenance is host-owned; failed private compilation must not grant new authority.

Affected declarations: PrototypeCompiler declaration/caller composition. The associated source diff is the proposed implementation, not a delivered product change.

Validation: Clean base archive plus the v0.9 proposed patch passed16 isolated fixtures, hash-bound activation3, SidebarPersistedStatusTests9 and linked-source Web/Worker/UpgradeRunner builds (17/14/0 warnings; zero errors). Root compile-only differential:384 definitions,zero diagnostics,377 normalized unchanged and seven expected delegation changes. These are artifact projects with existing local dependency DLLs and fake repositories where stated; no SQL, installed worker/recycle, full profile suite or Root bridge execution. Later changes require a fresh validation receipt; these counts do not approve a later patch.


## 2026-11-15 — Implemented reviewed v0.13 compiler boundary

Applied the reviewed file-specific source changes above to the owning compiler repository. Source/native environments are paired and strict; private provenance and candidate closure cannot widen authority. Root retains its null-environment path. No tool-policy hook or constructor/initializer post-dispatch guard was added; the F10 runtime wrapper is owned by core integration.

Actual validation: supplied source/native fixture compiled exclusively from this integrated interpreter source passed 110 assertions. Real focused compiler tests passed 50, skipped 1 (configured OpsAgent case); full suite passed 250, failed the same 5 baseline cases, skipped 1. Baseline before implementation was 249 passed/5 failed/1 skipped. Failures are two CLI-validation assertions, same-identity shadow-load expectation and two Ontology ToJSON ABI TypeLoadExceptions. Initial integration exposed an eager file.Info dereference for Root in-memory extern ASTs; Compiler.DeclareExternalVariables now uses file.Info?.FullName, restoring all 11 affected existing tests. Existing external-object coverage protects that path. New lifecycle test covers catch, finally and nested-argument invalidation with one native call and zero later effects. This is compiler-only proof, not installed Root, runtime F10, database, worker or staging validation.
## 2026-12-03 — Preserve prototype compiler failure causes
- DefinePrototypes keeps the original exception as InnerException while retaining existing source/explanation context. Without it, the safe private-admission classifier could mistake a native/ownership/internal fault for a language-only rejection.
- Validation evidence motivating change: current full compiler run 269 passed, 7 failed, 1 skipped; two added failures were native-denial append tests reclassified because this wrapper lost their cause. Five other failures match historical names but have not yet been freshly baseline-compared. Rerun pending; no installed proof. User-reviewed explicit commit approval remains required.

### Final implementation validation
- Both native-denial append compiler tests now pass after retaining the cause; full compiler271pass/5fail/1skip matches all277 per-name outcomes from the fresh pre-own-change source-backup interpreter with identical copied dependencies. Current Host runtime native-denial test asserts compiler error+InvalidOperationException cause+quarantine and passes within55/55 mounted/composition/Root-lazy tests.
- Serial consuming Host/Worker/Web builds passed zero errors. Evidence: core artifacts/private-admission-validation/validation-receipt.json and final/baseline TRX. No installed/package/browser/CRM acceptance. User review and explicit compiler commit approval are still required and have not been granted.

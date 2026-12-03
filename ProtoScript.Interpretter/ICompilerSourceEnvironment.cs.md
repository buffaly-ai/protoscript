# ICompilerSourceEnvironment.cs change history

## 2026-11-15 — Proposed Root/User POC (not applied)

Construct source/native authority with the compiler, reject private native declarations and out-of-mount source access, and preserve the unrestricted Root default. Shared declaration provenance is host-owned; failed private compilation must not grant new authority.

Affected declarations: ResolveInclude. The associated source diff is the proposed implementation, not a delivered product change.

Validation: Clean base archive plus the v0.9 proposed patch passed16 isolated fixtures, hash-bound activation3, SidebarPersistedStatusTests9 and linked-source Web/Worker/UpgradeRunner builds (17/14/0 warnings; zero errors). Root compile-only differential:384 definitions,zero diagnostics,377 normalized unchanged and seven expected delegation changes. These are artifact projects with existing local dependency DLLs and fake repositories where stated; no SQL, installed worker/recycle, full profile suite or Root bridge execution. Later changes require a fresh validation receipt; these counts do not approve a later patch.


## 2026-11-15 — Implemented reviewed v0.13 compiler boundary

Applied the reviewed file-specific source changes above to the owning compiler repository. Source/native environments are paired and strict; private provenance and candidate closure cannot widen authority. Root retains its null-environment path. No tool-policy hook or constructor/initializer post-dispatch guard was added; the F10 runtime wrapper is owned by core integration.

Actual validation: supplied source/native fixture compiled exclusively from this integrated interpreter source passed 110 assertions. Real focused compiler tests passed 50, skipped 1 (configured OpsAgent case); full suite passed 250, failed the same 5 baseline cases, skipped 1. Baseline before implementation was 249 passed/5 failed/1 skipped. Failures are two CLI-validation assertions, same-identity shadow-load expectation and two Ontology ToJSON ABI TypeLoadExceptions. Initial integration exposed an eager file.Info dereference for Root in-memory extern ASTs; Compiler.DeclareExternalVariables now uses file.Info?.FullName, restoring all 11 affected existing tests. Existing external-object coverage protects that path. New lifecycle test covers catch, finally and nested-argument invalidation with one native call and zero later effects. This is compiler-only proof, not installed Root, runtime F10, database, worker or staging validation.
## 2026-12-03 — Typed safe admission rejection
- Added PrivateModuleAdmissionException with compiler-internal construction and ModulePath. It distinguishes pre-publication private candidate rejection from quarantine-worthy ownership/internal/live activation failures; no source or native permission is added.
- Validation: implementation in progress; no tests or installed acceptance claimed yet. Commit remains subject to this repository's explicit user review/approval policy.

### Final implementation validation
- Full compiler271pass/5fail/1skip exactly matches all277 per-name outcomes from a freshly rebuilt pre-own-change interpreter using byte-preserving source backups (foreign changes retained). Current consuming isolated Host/Worker/Web builds passed zero errors; mounted runtime/composition/Root lazy VSTest55/55 passed, including safe receipt/no publication and native-security/post-publication quarantine.
- Evidence: core artifacts/private-admission-validation/validation-receipt.json,Compiler.BeforeFix.csproj and results/*.trx. No installed/package/browser/CRM or credential acceptance. The new exception adds no authority. Compiler commit remains blocked by this repository's user-reviewed explicit-approval policy; no unrelated edits staged or committed.

# CandidateCompilationArena.cs history

## 2026-11-06 - Proposed critic v4 change

- Affected entry points: DeclareDefinition, BorrowScope, Borrow, Declare, IsCandidate.
- Change and reason: Provide nonpublishing candidate descriptors and write-local scopes; explicit candidate membership replaces numeric-range inference. Borrowed source metadata is read-only and requires the documented isolation regressions.
- Validation: design-only proposal; artifact-graph compile and focused runner receipts are linked in v4 validation-summary.json. No deployed/product acceptance execution is claimed; G01-G10 integration parameters remain implementation acceptance.

## 2026-11-06 — Applied source and actual compiler proof
- Replaced obsolete proposal-only header after implementation. New owning CandidateCompilationArenaTests passes real create, partial, generic method and rejected-reference isolation snapshots including registry/scope/diagnostics, then ordinary compile. Broader suite result retained in implementation artifacts; no staging claim.


## 2026-11-06 — Applied implementation validation
- Implemented the file-specific change described above in owning source under the approved v4 task; proposal-only status is superseded for this implementation, not installed delivery.
- Compiler suite249pass/5existing failures/1skip vs baseline247pass/6fail/1skip. New actual arena test passes. Existing failures concern shared assembly/runtime dependencies; no new failing names. Staging/worker integration remains an explicit delivery gate.

## 2026-11-15 — Proposed Root/User POC (not applied)

Construct source/native authority with the compiler, reject private native declarations and out-of-mount source access, and preserve the unrestricted Root default. Shared declaration provenance is host-owned; failed private compilation must not grant new authority.

Affected declarations: CandidateCompilationArena declaration/caller composition. The associated source diff is the proposed implementation, not a delivered product change.

Validation: Clean base archive plus the v0.9 proposed patch passed16 isolated fixtures, hash-bound activation3, SidebarPersistedStatusTests9 and linked-source Web/Worker/UpgradeRunner builds (17/14/0 warnings; zero errors). Root compile-only differential:384 definitions,zero diagnostics,377 normalized unchanged and seven expected delegation changes. These are artifact projects with existing local dependency DLLs and fake repositories where stated; no SQL, installed worker/recycle, full profile suite or Root bridge execution. Later changes require a fresh validation receipt; these counts do not approve a later patch.


## 2026-11-15 — Implemented reviewed v0.13 compiler boundary

Applied the reviewed file-specific source changes above to the owning compiler repository. Source/native environments are paired and strict; private provenance and candidate closure cannot widen authority. Root retains its null-environment path. No tool-policy hook or constructor/initializer post-dispatch guard was added; the F10 runtime wrapper is owned by core integration.

Actual validation: supplied source/native fixture compiled exclusively from this integrated interpreter source passed 110 assertions. Real focused compiler tests passed 50, skipped 1 (configured OpsAgent case); full suite passed 250, failed the same 5 baseline cases, skipped 1. Baseline before implementation was 249 passed/5 failed/1 skipped. Failures are two CLI-validation assertions, same-identity shadow-load expectation and two Ontology ToJSON ABI TypeLoadExceptions. Initial integration exposed an eager file.Info dereference for Root in-memory extern ASTs; Compiler.DeclareExternalVariables now uses file.Info?.FullName, restoring all 11 affected existing tests. Existing external-object coverage protects that path. New lifecycle test covers catch, finally and nested-argument invalidation with one native call and zero later effects. This is compiler-only proof, not installed Root, runtime F10, database, worker or staging validation.

# EnvironmentLifecycleTests.cs history

## 2026-11-15 — Compiler quarantine regression coverage
Added InvalidatingNativeCall_BypassesCatchFinallyAndFurtherEffects and synthetic scalar-only LifecycleNativeFixture. Three actual mounted-source/native compiler scenarios cover catch, finally and nested argument recovery; invalidation must escape as EnvironmentQuarantinedException, perform exactly one native effect and reject subsequent source leases. This tests compiler/interpreter lifecycle, not the separate core F10 invocation-exit wrapper or live worker activation.

Validation: focused owning compiler run passed 50 tests with 1 configured skip. Full suite passed 250, failed the same 5 baseline failures and skipped 1; baseline was 249/5/1. Supplied source/native fixture passed 110 checks against integrated source. No deployment or installed isolation claim.

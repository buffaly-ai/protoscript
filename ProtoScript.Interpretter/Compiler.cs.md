# Compiler.cs Change History

## Implicit Prototype Receiver Native Members (2026-09-06)
- Added bounded fallback resolution for unresolved bare identifiers inside prototype method scope so native `Ontology.Prototype` members such as `PrototypeName` resolve equivalently to explicit `this.PrototypeName`.
- Design Decision: preserve normal lexical precedence by trying locals, parameters, declared fields, globals, generic type parsing, and qualified paths first; only unresolved method-scope bare identifiers use the current prototype receiver fallback.

## Numeric Comparison Operands (2026-08-21)
- Expanded comparison-operator compilation from integer-only operands to the supported numeric CLR primitives: byte/sbyte, short/ushort, int/uint, long/ulong, float, double, and decimal.
- Design Decision: score-threshold expressions such as `topScore >= 0.5` are valid ProtoScript numeric comparisons and should compile instead of producing an unsupported integer-only diagnostic that later cascades into null-expression interpretation.

## Initializer RHS Diagnostics (2026-08-21)
- Added an explicit diagnostic for capitalized boolean literal tokens `True` and `False`; ProtoScript boolean literals are lowercase `true` and `false`, so these tokens should not fall through as unresolved identifiers.
- Design Decision: report literal-casing mistakes at identifier compilation time so initializer assignment failures surface an actionable language diagnostic instead of later producing a null compiled expression.

## Cold Lazy Function Body Scope (2026-08-07)
- Record the exact `FunctionRuntimeInfo` created for each parsed `FunctionDefinition` and use that declaration when compiling its body.
- Design Decision: body compilation must not rebind by name because common prototype method names such as `Execute` are ambiguous, and an incidental caller scope during strict lazy activation must not select or hide a different declaration.

## Missing Function Annotation Collection Contract (2026-08-07)
- Changed function-annotation compilation to return an empty statement list after emitting a missing-function diagnostic instead of returning `null`.
- Resolve file-level function annotations from the global symbol scope where those functions are declared, rather than from incidental active compiler scope.
- Design Decision: compilation stages aggregate statement collections with `AddRange`; a known diagnostic path must preserve that collection contract so strict lazy compilation reports the real missing-symbol diagnostic rather than throwing `ArgumentNullException(collection)`.

## Include Missing-File Diagnostics (2026-03-12)
- Updated include-file parsing flow to carry include-site context into missing-file failures.
- Design Decision: wrap missing include targets as `ProtoScriptCompilerException` with `IncludeStatement.Info` so callers receive file/offset for the failing include line instead of a contextless runtime error.

## StringRef Built-in Type Registration (2026-03-13)
- Added built-in type aliases `StringRef` and `stringref` during compiler initialization.
- Design Decision: expose string-reference return/parameter contracts without requiring project-level imports.

## Method Evaluation Null-Guard Diagnostics (2026-03-13)
- Hardened `Compile(MethodEvaluation)` to report diagnostics when method name is missing, `nameof` has no parameters, or a non-function symbol is invoked.
- Design Decision: convert prior `NullReferenceException` crash paths into actionable compiler diagnostics with statement context so best-effort mode can skip offending files cleanly.

## Dotnet Collection Initializer Entry Lowering (2026-04-15)
- Updated dotnet `new` compilation to bucket initializer entries by kind during lowering: named member assignments map into `DotNetNewInstance.MemberInitializers`, and collection-style entries map into `DotNetNewInstance.CollectionInitializers`.
- Design Decision: keep initializer lowering explicit and typed in `DotNetNewInstance` rather than rejecting collection entries at compile time, so runtime can apply deterministic initializer semantics.
- Note: this trimmed feature pass is scoped to member + collection entry lowering for dotnet `new` object creation.

## Preserve Host Type Identity During Shadow Loading (2026-07-15)
- Reuse an already loaded assembly when a file reference has the same assembly identity and exact file hash.
- Design Decision: unchanged host contracts must retain the default load-context type identity, while changed same-version DLLs continue through shadow loading for hot reload.

## Opt-in load timing (2026-09-07)
- BUFFALY_PROTOSCRIPT_LOAD_TIMING=1 enables per-compiler correlated project/include-parse/stage/file/prototype/lazy-append timing. Disabled by default; no changes to module discovery or execution order.
- Detail rows record only operations >=10ms, capped at100 per compiler. Stage totals include nested detail timings and must not be added to them. No source contents or credentials logged.

## 2026-10-10 — Check included identity before reading/parsing
- GetIncludedFiles now checks a per-traversal successful-file set before TryParse in wildcard and literal branches; preserve depth-first first-seen order and the existing duplicate detector. Failed best-effort includes are not recorded as successful, preserving per-site callbacks/placeholders.
- The parallel helper atomically reserves identity before parsing, preventing concurrent diamond branches from rereading the same input; failed placeholders release the reservation. Existing parallel traversal order/root behavior is unchanged.
- No global file cache, logger suppression or parser changes. Source and precompiled JSON includes share the same file identity; lazy callbacks and strict missing-file errors remain intact.
- Validation: 29/29 focused include/CLI/lazy tests passed, including deleted-target proof that duplicate inputs are never reread, diamond wildcard order, cycles, best-effort errors, precompiled preference and cross-operation edits. Staging validation pending. ProtoScript commit requires explicit post-review approval per AGENTS.md.

## 2026-10-11 — Approved commit and delivery preparation
- Matt explicitly approved committing the reviewed four-file include fix and finishing staging validation. The scoped implementation remains unchanged; unrelated quiet-parser modifications are excluded.
- Fresh include/CommandLine/lazy filtered run passed 22/22 with zero failures/skips. This narrower current filter is not the earlier 29-case receipt. Installed pre-delivery harness still fails four duplicate-read proofs (10/14 pass), confirming the deployment gap. Canonical registered build and installed verification follow the commit; no Matt-local update or restart is authorized.

## 2026-10-11 — Registered Build 1189 installed staging acceptance
- Implementation commit ad5286e2baca3a0f073bb92dd6e7e3e4de0d7d09 delivered through canonical Build 1189, package construction and validation succeeded separately. Staging wrapper applied that exact validated Build ID; health returned HTTP 200 and HOST_START_SUCCEEDED.
- Installed-only regression harness passed 14/14 independently for worker and web layouts (same nine include/five snapshot scenarios, not 28 distinct tests). All four previously failing duplicate-read proofs now pass; ordering, cycles, strict/best-effort errors, precompiled identity and subsequent-operation freshness remain checked. Installed compiler SHA256 C5A27FE4E326D0033B11D2D2357C1C80A7A4A91043FA9CB7B894101E5FDF556A matches exact immutable package in both layouts.
- First service-owned apply failed before copying because its SQL identity lacked sysadmin; verified existing Administrator identity and reran the same canonical wrapper without grants or rebuild. No Matt-local DLL changes or process restart, global logger changes, shadow-mode changes or whole-machine speedup claim. Evidence is in System Latency 10-6 artifacts/include-snapshot-fixes/staging1189-results and acceptance report.

## 2026-11-06 - Proposed critic v4 change

- Affected entry points: ValidateDefinitionWithoutPublication, Compile literal and prototype resolution.
- Change and reason: Compile an independent candidate AST against local symbol views with local diagnostics. Arena-only literal/parent resolution avoids live registration; generic compiler behavior stays unchanged.
- Validation: design-only proposal; artifact-graph compile and focused runner receipts are linked in v4 validation-summary.json. No deployed/product acceptance execution is claimed; G01-G10 integration parameters remain implementation acceptance.

## 2026-11-06 — Applied implementation validation
- Implemented the file-specific change described above in owning source under the approved v4 task; proposal-only status is superseded for this implementation, not installed delivery.
- Compiler suite249pass/5existing failures/1skip vs baseline247pass/6fail/1skip. New actual arena test passes. Existing failures concern shared assembly/runtime dependencies; no new failing names. Staging/worker integration remains an explicit delivery gate.

## 2026-11-15 — Proposed Root/User POC (not applied)

Construct source/native authority with the compiler, reject private native declarations and out-of-mount source access, and preserve the unrestricted Root default. Shared declaration provenance is host-owned; failed private compilation must not grant new authority.

Affected declarations: RegisterDeclarationSource, ValidateDefinitionOwnership, ReserveSharedDeclarations, RequireEnvironmentSource, ValidatePrivateFileWithoutPublication, ValidatePrivateFilesWithoutPublication, GetAllIncludedFiles, GetDotNetMemberReference. The associated source diff is the proposed implementation, not a delivered product change.

Validation: Clean base archive plus the v0.9 proposed patch passed16 isolated fixtures, hash-bound activation3, SidebarPersistedStatusTests9 and linked-source Web/Worker/UpgradeRunner builds (17/14/0 warnings; zero errors). Root compile-only differential:384 definitions,zero diagnostics,377 normalized unchanged and seven expected delegation changes. These are artifact projects with existing local dependency DLLs and fake repositories where stated; no SQL, installed worker/recycle, full profile suite or Root bridge execution. Later changes require a fresh validation receipt; these counts do not approve a later patch.


## 2026-11-15 — Implemented reviewed v0.13 compiler boundary

Applied the reviewed file-specific source changes above to the owning compiler repository. Source/native environments are paired and strict; private provenance and candidate closure cannot widen authority. Root retains its null-environment path. No tool-policy hook or constructor/initializer post-dispatch guard was added; the F10 runtime wrapper is owned by core integration.

Actual validation: supplied source/native fixture compiled exclusively from this integrated interpreter source passed 110 assertions. Real focused compiler tests passed 50, skipped 1 (configured OpsAgent case); full suite passed 250, failed the same 5 baseline cases, skipped 1. Baseline before implementation was 249 passed/5 failed/1 skipped. Failures are two CLI-validation assertions, same-identity shadow-load expectation and two Ontology ToJSON ABI TypeLoadExceptions. Initial integration exposed an eager file.Info dereference for Root in-memory extern ASTs; Compiler.DeclareExternalVariables now uses file.Info?.FullName, restoring all 11 affected existing tests. Existing external-object coverage protects that path. New lifecycle test covers catch, finally and nested-argument invalidation with one native call and zero later effects. This is compiler-only proof, not installed Root, runtime F10, database, worker or staging validation.
## 2026-12-03 — Independent private module admission
- CompileAndAppendModule now emits PrivateModuleAdmissionException only for isolated candidate diagnostics or compiler-language exceptions with no underlying fault, before live publication. CompileFileList preserves unexpected inner exceptions; ownership/internal failures remain fatal.
- ValidatePrivateFilesWithoutPublication checks explicit candidates and eager dependencies without compiling unrelated lazy siblings. Host full-graph ownership validation must still reject conflicting names.
- Validation: implementation in progress; no test or installed acceptance claimed yet. Existing unrelated worktree changes are preserved; compiler commit requires explicit user review/approval.

### Admission review clarification
- Language exception receipts use Explanation or Message when absent. Malformed token/syntax, native-surface denial, ownership violations and unexpected exceptions deliberately remain fatal rather than being reclassified as missing dependencies. The supported recovery scope is well-formed optional private skill compilation.
- Release owning interpreter build passed (817 warnings, zero errors); host build with isolated compiler references passed (42 warnings, zero errors). No installed runtime or deployment is claimed; focused regressions remain in progress.

### Final implementation validation and provenance
- Serial owning interpreter Release build passed zero errors. Full owning compiler suite:271 passed,5 failed,1 skipped of277. A fresh pre-own-change interpreter compiled using exact pre-edit Compiler.cs/ICompilerSourceEnvironment.cs/PrototypeCompiler.cs backups plus unchanged remaining current source and identical copied test dependencies reproduced271/5/1; all277 per-name outcomes match. Five failures: two CLI interpretation assertions, same-identity shadow-load expectation and two Ontology ToJSON ABI failures. This comparison preserves foreign dirty changes; it is not a clean-HEAD baseline.
- Consuming current Host/Worker/Web isolated Release builds passed zero errors; owning mounted runtime/composition/Root lazy VSTest55/55 passed, including optional foreign dependency rejection, unchanged runtime state, owning-vs-second-app same private source, valid authoring and fatal security/post-publication controls. Evidence is core artifacts/private-admission-validation/{validation-receipt.json,Compiler.BeforeFix.csproj,results/*.trx}.
- No installed/package/browser/CRM/credential acceptance or repository lib publication. This batch changes only compiler admission/cause retention; existing unrelated edits remain preserved. Explicit user review and commit approval required by AGENTS.md have not yet been granted for this batch.

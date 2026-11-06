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

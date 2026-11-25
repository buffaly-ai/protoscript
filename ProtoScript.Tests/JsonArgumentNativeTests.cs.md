# JsonArgumentNativeTests.cs history

## 2026-11-25 — Input-only JSON contract regression
Test that explicitly composed static facade signatures may accept JsonObject data while its constructor/ToJSON members remain unavailable. Test that JsonObject returns and arbitrary object/Task arguments still fail native admission. This protects User ToRunAction's object args without granting native handles.
Validation: owning clean HEAD archive plus only the input contract change passes 3/3 selected input/native/candidate tests, including these two cases. Initial compile failed because ProtoScript.Type shadowed System.Type; corrected qualification. No pending shared-source native/parser work is used or accepted by this batch.

# Increment 174 — Align native-host contract guard with cancellable shell shutdown

- After Increment 173 changed `DoMainPageClosing` from `void` to `bool` and made `MainFormNew_FormClosing` propagate a failed document close through `e.Cancel`, the separate `Test-NativeDocumentHostContract.ps1` still asserted the former void call pattern.
- Updated its shutdown assertions to require the scoped shutdown flag, `if (!DoMainPageClosing()) e.Cancel = true`, the `finally` reset, and the boolean `DoMainPageClosing` signature.
- No production code or test behavior changed; this removes a stale source-guard expectation that would reject the intended cancellation fix.

**Validation:** re-fetched MainFormNew and both lifecycle guards; confirmed the revised regexes match the current production shutdown block and the new boolean signature. PowerShell execution and CI remain pending.

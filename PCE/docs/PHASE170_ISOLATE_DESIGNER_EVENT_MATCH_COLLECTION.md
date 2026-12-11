# Increment 170 — Isolate the Designer event-match collection

- Renamed the script-local `$matches` collection to `$designerEventMatches` at its declaration, iteration sites, and final count output.
- This avoids colliding with PowerShell's automatic `$Matches` variable, which is populated by the `-match` operator later in the same guard.
- No assertions, production code, or runtime behavior changed.

**Validation:** the updated script was re-fetched from the feature branch and all three references use the explicit collection name. PowerShell execution and Windows CI remain pending.

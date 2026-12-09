# IEC 61131 FFB Editor

## .NET Framework 4.8 / Visual Studio 2019 baseline

The maintained solution and the native WinForms host are being migrated on **.NET Framework 4.8** for Visual Studio 2019 16.11. See `docs/DOTNET_FRAMEWORK_48_MIGRATION.md` for the exact scope and limitations. The native host is not yet wired to the legacy compiler, project/session model, or FBD/Ladder/SFC editors. Syncfusion references remain in the legacy application and have not yet been removed. Use `PCE.Modern.sln` to open the native host alone, or `PCE_1.sln` for the legacy solution plus host. Run `build-modern-host-vs2019.cmd` to build the native host independently. The full legacy solution uses `build-net48-vs2019.cmd` and requires all external/proprietary dependencies listed in `docs/MISSING_BUILD_DEPENDENCIES.txt`.

## Current migration status

The native `PCE.Modern` host is a separate .NET Framework 4.8 WinForms application. It currently supports ST/IL text editing, project-container inspection and structural validation, but it is not yet connected to the legacy engineering object model or IEC compiler. The legacy application still contains active Syncfusion dependencies. See `README_MODERN.md`, `docs/SYNCFUSION_REFERENCE_AUDIT.md`, and the phase notes for details.

## Phase 20 — Remove unused Syncfusion GroupBar contracts

Removed dead GroupBar interfaces and unused GroupBarItem allocations, and renamed the already-native Ladder toolbox field to remove the obsolete Syncfusion identifier. See `docs/PHASE20_REMOVE_UNUSED_SYNCFUSION_GROUPBAR.md`. The legacy editor and main docking/menu system still have active Syncfusion dependencies.

- Native shell window layout persistence (window bounds/maximized state, Project Explorer visibility/width, Output visibility; per-user XML under LocalAppData).

Phase 34 adds a span-based ST/IL lexical highlighter in the separate native editor, including nested block comments, quoted strings, IEC based integers and exponent-form numbers. It remains lexical colouring only, not a compiler/parser replacement. See `docs/PHASE34_ST_IL_LEXICAL_HIGHLIGHTER.md`.

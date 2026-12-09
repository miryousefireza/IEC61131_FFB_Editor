# IEC61131 FFB Editor

Windows desktop engineering environment for IEC 61131-3 function-block projects.

## Repository layout

```text
.
├── PCE/
│   ├── PCE_1.sln                  # Legacy Windows Forms application
│   ├── PCE_1.csproj               # Main .NET Framework 4.8 project
│   ├── PCE.Modern.sln             # Native editor modernization solution
│   ├── PCE.Modern/                # Native WinForms editor shell and controls
│   ├── PCE.Completion.Contracts/  # Shared completion contracts
│   ├── Shared/                    # Shared language/editor infrastructure
│   ├── FFB/                       # Function-block editor and domain code
│   ├── ControlLibrary/            # Reusable UI controls
│   ├── docs/                      # Engineering notes and migration phases
│   └── packages/                  # Existing NuGet package dependencies
└── PCE_DLL/                       # Existing application/runtime dependencies
```

## Solutions and target framework

- `PCE/PCE_1.sln` — legacy application; the primary project targets .NET Framework 4.8.
- `PCE/PCE.Modern.sln` — native editor modernization work; targets .NET Framework 4.8.

Build with Visual Studio 2019 or a compatible Visual Studio installation that has the .NET Framework 4.8 targeting pack and the required third-party dependencies.

## Current modernization status

The modernization work is incremental. The native editor currently contains ST/IL editing foundations, shared IEC 61131 lexical scanning, identifier-context extraction, basic completion, navigation, indentation, and related editor workflows. The legacy application still contains Syncfusion-dependent code, including the legacy `CodeEditor` and portions of the main window/docking UI. **Syncfusion has not yet been fully removed.** The native editor is not yet a complete replacement for all legacy FBD/Ladder/SFC engineering, serialization, build, and debugging workflows.

See `PCE/docs/` for phase notes and known migration constraints.

## Repository hygiene

Build outputs, Visual Studio user state, and temporary files are excluded by `.gitignore`. Existing dependency binaries and package assets are retained where the projects currently reference them; review their redistribution licenses before publishing this repository publicly.

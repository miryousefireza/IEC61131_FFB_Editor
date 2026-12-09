# Phase 18 — Native appearance settings

## Changes

- Rebuilt `ControlLibrary/CommonForms/AppearanceSetting` using standard .NET Framework WinForms controls only.
- Replaced the Syncfusion TreeViewAdv with a native TreeView and retained the five language categories (FBD, SFC, Ladder, ST, IL).
- Replaced Syncfusion color UI / color picker controls with the standard ColorDialog and native buttons.
- Replaced Syncfusion FontComboBox with a native font-family ComboBox and added font size and bold controls.
- Added a live preview and an `AppearanceOptions` result returned after Apply.
- Added a resizable split layout, minimum form size, Segoe UI shell typography, and native tab pages.

## Scope and compatibility

The original `AppearanceSetting` class had no references from other C# files in this project. The form's public constructor remains unchanged. Its former designer controls were private and had no external callers. The new result is exposed through `SelectedOptions`; wiring it into the editor's persisted per-language theme settings remains a separate integration task because no existing caller or settings contract was found.

## Static validation

- Project XML parses and remains targeted at .NET Framework 4.8.
- Both AppearanceSetting source files remain included in the project.
- No Syncfusion type or namespace remains in the AppearanceSetting implementation or its `.resx`.
- The number of C# files containing the text `Syncfusion` decreased from 13 to 12.
- Seven Syncfusion assembly references remain in `PCE_1.csproj`; they are still used by the main menu/docking and legacy editor code and were not removed speculatively.

## Not verified

A full VS2019/MSBuild compile and interactive WinForms run were not possible in this environment. This phase is a focused native-control migration, not a claim that the entire application is already Syncfusion-free.

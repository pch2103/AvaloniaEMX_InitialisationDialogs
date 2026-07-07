# AGENTS.md — InstallatorEremexAvalonia

## Quick start

```powershell
dotnet build
dotnet run --project InstallatorEremexAvalonia
```

No test, lint, or typecheck projects exist. The only verification is building.

## Architecture

- **Single** .NET 8 / Avalonia 11.3.8 desktop app (`WinExe`), with **Eremex commercial controls** (v1.3.x).
- **Code-behind wizard** — no MVVM, no DI, no navigation service. `MainWindow` holds a named `ContentControl` (`MainContentControl`). Each Stage `UserControl` references `VisualRoot` to call `ShowStageN()` methods directly on `MainWindow`.
- **No `ViewModels/`, `Models/`, or `Services/`** directories. All logic is in `Views/*.axaml.cs`.
- `CommunityToolkit.Mvvm` is referenced only for `ObservableObject` used in `Stage3-Components.axaml.cs` — not a real MVVM setup.
- Entrypoint: `Program.cs` → `App.axaml.cs` → `MainWindow`.

## Stage flow

`MainWindow` creates each stage in code-behind and injects data via constructor args.

| Stage | File | Purpose |
|-------|------|---------|
| 1 | `Stage1-LanguageSelect` | Language picker |
| 2 | `Stage2-InstallationType` | Install type selection |
| 3 | `Stage3-Components` | Component tree (Eremex TreeList) |
| 4 | `Stage4_InstallingPackages` | Progress/splash with 4s delay |
| 5 | `Stage5-Splash1` | Splash screen |
| 6 | `Stage6-License` | License agreement |
| 7 | `Stage7_ConsentMetadata` | Consent form |
| 8 | `Stage8_СalculationMetadata` | Calculation tool |

## Styling

- Theme: `Eremex.Avalonia.Themes.DeltaDesign` (Dark variant)
- Styles loaded in `App.axaml` in order: DeltaDesignTheme → CustomDarkTheme → ControlsCustomStyles → WindowStyles
- Resource overrides: `ModifiedResourcesColor.axaml` before `ModifiedResources.axaml`
- Window is borderless (`SystemDecorations="None"`), custom drag title bar.

## Conventions

- **Compiled bindings enabled** (`AvaloniaUseCompiledBindingsByDefault=true`) — use `x:DataType` and avoid reflection-based binding.
- **Cyrillic comments and class names** — some stage names contain Russian text (e.g. `Stage8_СalculationMetadata` with a Cyrillic "С"). Preserve them as-is.
- Stage files use a mix of naming styles: `Stage1-LanguageSelect`, `Stage4_InstallingPackages`, `Stage8_СalculationMetadata`. Follow the existing convention per file.
- Navigation is imperative — do not introduce a ViewModel navigation service.
- `LanguageEnum.cs` uses `[Display]` and `[Image]` attributes for localized strings.

## Gotchas

- Eremex NuGet packages require a commercial license — `dotnet restore` may fail without a configured Eremex NuGet feed or license.
- Only **Debug** configuration includes `Avalonia.Diagnostics` (see csproj conditional).
- app.manifest is required on Windows for window transparency — do not remove.

## AI Behavior Rules (Правила поведения ИИ)

- **CRITICAL: NEVER introduce MVVM or Dependency Injection (DI).** Keep all logic strictly inside Code-behind (`*.axaml.cs`). If a state change needs to affect the UI, update the controls or call `MainWindow` methods directly.
- **Do not refactor naming conventions.** Even though stage files mix dashes and underscores (e.g., `Stage1-LanguageSelect` vs `Stage4_InstallingPackages`), you must strictly match the filename pattern when modifying or referencing that specific stage.
- **Preserve Cyrillic.** Do not attempt to fix or translate Cyrillic characters in class names or filenames (e.g., `Stage8_СalculationMetadata` uses Cyrillic "С").
- **Default to Small Diffs.** Do not rewrite whole files to change a single behavior or UI property. Modify only the lines relevant to the task.

## Avalonia & Eremex Controls Coding Rules

- **Strict Compiled Bindings:** Since `AvaloniaUseCompiledBindingsByDefault=true` is enabled, you MUST always specify `x:DataType` when using any `{Binding ...}` in AXAML files. Avoid reflection-based bindings.
- **Eremex UI Controls:** When modifying data trees, tables, or complex editors, prioritize using **Eremex controls** (such as `TreeListControl`, `TextEditor`, `ButtonEdit`) rather than standard Avalonia controls. Always match the `v1.3.x` API.
- **Event Handlers:** Add UI event handlers in AXAML (e.g., `Click="OnNextButtonClick"`) and implement their private/protected methods inside the corresponding `.axaml.cs` file.

## Build & Validation Workflow

- **Only Use dotnet build:** To verify changes, use ONLY `dotnet build`. Do not try to run tests (`dotnet test`) or linters, as they do not exist in this project.
- **Do not modify app.manifest:** The project relies on custom window transparency and borderless rendering. Never touch or remove `app.manifest` or conditional compilation symbols for `Avalonia.Diagnostics`.

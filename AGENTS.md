# AGENTS.md — AvaloniaEMX_InitialisationDialogs

## Quick start

```powershell
dotnet build
dotnet run --project AvaloniaEMX_InitialisationDialogs
```

No test, lint, or typecheck projects exist. The only verification is building.

## Architecture

- **Single** .NET 8 / Avalonia 11.3.8 desktop app (`WinExe`), with **Eremex commercial controls** (v1.3.x).
- **Code-behind wizard** — no MVVM, no DI, no navigation service. `MainWindow` (extends Eremex `MxWindow`) holds a named `ContentControl` (`MainContentControl`). Each Stage `UserControl` references `VisualRoot` to call `ShowStageN()` methods directly on `MainWindow`.
- **No `ViewModels/`, `Models/`, or `Services/`** directories. All logic is in `Views/*.axaml.cs`.
- No MVVM. `Stage3_Components` uses self-DataContext (`this.DataContext = this`), not a separate ViewModel.
- **Reusable controls** exist in `Views/`: `InfoBlockView` and `ErrorBlockView` — `UserControl` subclasses with `StyledProperty<string>` for `HeaderText`/`BodyText`.
- Entrypoint: `Program.cs` → `App.axaml.cs` → `MainWindow`.

## Stage flow

`MainWindow` creates each stage in code-behind and injects data via constructor args.

| Stage | File | Purpose | Next → | ← Prev |
|-------|------|---------|--------|--------|
| 1 | `Stage1_LanguageSelect` | Language picker | Stage2 | — |
| 2 | `Stage2_InstallationType` | Install type selection | Stage3 | Stage1 |
| 3 | `Stage3_Components` | Component tree (Eremex TreeList) | Stage4 | Stage2 |
| 4 | `Stage4_InstallingPackages` | Progress/splash with 4s delay | Stage5 (auto) | — |
| 5 | `Stage5_Splash1` | Splash screen | Stage6 | Stage3 |
| 6 | `Stage6_License` | License agreement | Stage7 | Stage5 |
| 7 | `Stage7_ConsentMetadata` | Consent form | Stage8 | Stage6 |
| 8 | `Stage8_СalculationMetadata` | Calculation tool | Stage9 | Stage7 |
| 9 | `Stage9_DiskSelection` | Disk selection (DriveInfo) | Stage10 | Stage8 |
| 10 | `Stage10_ComponentsSelection` | Component selection (Eremex CheckEditor) | Stage11 | Stage9 |
| 11 | `Stage11_SetupType` | Setup type (Radio + InfoBlockView) | Stage12 | Stage10 |
| 12 | `Stage12_DomainJoin` | Domain join options | Stage13 | Stage11 |
| 13 | `Stage13_ParametersCheck` | Parameter summary review | Stage14 | Stage12 |
| 14 | `Stage14_InstallProgress` | Progress bar (auto-advances) | Stage15 (auto) | — |
| 15 | `Stage15_InstallComplete` | Installation complete, close | — | Stage14 |

## Styling

- Theme: `Eremex.Avalonia.Themes.DeltaDesign` (Dark variant)
- Styles loaded in `App.axaml` in order: DeltaDesignTheme → CustomDarkTheme → ControlsCustomStyles → WindowStyles
- Resource overrides: `ModifiedResourcesColor.axaml` before `ModifiedResources.axaml`
- Window is borderless (`SystemDecorations="None"`), custom drag title bar.

## Conventions

- **Compiled bindings enabled** (`AvaloniaUseCompiledBindingsByDefault=true`) — use `x:DataType` and avoid reflection-based binding.
- **Cyrillic comments and class names** — some stage names contain Russian text (e.g. `Stage8_СalculationMetadata` with a Cyrillic "С"). Preserve them as-is.
- **Unified naming convention** — all stage files use underscores: `Stage1_LanguageSelect`, `Stage4_InstallingPackages`, `Stage8_СalculationMetadata`. Class names match filenames (same underscore format).
- `Stage7_ConsentMetadata` class was fixed from the original `Stage7__ConsentMetadata` (double underscore) — do not reintroduce the double underscore.
- Navigation is imperative — do not introduce a ViewModel navigation service.
- `LanguageEnum.cs` uses `[Display]` and `[Image]` attributes for localized strings.

## Gotchas

- Eremex NuGet packages require a commercial license — `dotnet restore` may fail without a configured Eremex NuGet feed or license.
- Only **Debug** configuration includes `Avalonia.Diagnostics` (see csproj conditional).
- app.manifest is required on Windows for window transparency — do not remove.
- `.gitignore` is in the repo root — standard .NET/Avalonia rules (bin/, obj/, .vs/, .idea/, NuGet artifacts). Do not remove or override.
- `Stage12_DomainJoin` now forwards to `Stage13_ParametersCheck`.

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

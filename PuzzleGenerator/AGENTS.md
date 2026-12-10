# PuzzleGenerator

WinUI 3 desktop app. .NET 10, Windows App SDK 1.8, single-project MSIX packaging.

## Layout

- `PuzzleGenerator/` — app project (`PuzzleGenerator.csproj`)
  - `App.xaml(.cs)` — entry point; statics `App.Window`, `App.DispatcherQueue`, `App.WindowHandle` for interop
  - `MainWindow.xaml(.cs)` — shell window (Mica backdrop, `TitleBar`, root `Frame`); keep it thin
  - `MainPage.xaml(.cs)` — primary page; add new UI as sibling pages, not in MainWindow
  - `ViewModels/` — view models using CommunityToolkit.Mvvm source generators
- `UnitTestApp/` — MSTest project; runs via `dotnet test` or VS Test Explorer

## Build

- `dotnet build PuzzleGenerator.slnx` — the .slnx defaults to the first listed platform (ARM64); pass `-p:Platform=x64` on this machine, e.g. `dotnet build PuzzleGenerator.slnx -p:Platform=x64`
- Tests: `dotnet test PuzzleGenerator.slnx -p:Platform=x64` (testhost must match the installed x64 runtime)
- `PuzzleGenerator.csproj` sets `WindowsAppSdkDeploymentManagerInitialize=false` so its assembly loads in the unpackaged testhost; packaged runs don't need it
- Platforms: x86, x64, ARM64

## Conventions

- MVVM only: no logic in code-behind beyond `InitializeComponent` and navigation glue
- ViewModels use `[ObservableProperty]` partial properties and `[RelayCommand]` (CommunityToolkit.Mvvm 8.4+)
- Prefer compiled `{x:Bind}` bindings over `{Binding}`
- Add unit tests in `UnitTestApp/` when business logic is introduced
- Scoped rules for XAML/UI work live in `.devin/rules/`

# PuzzleGenerator

WinUI 3 desktop app. .NET 10, Windows App SDK 1.8, single-project MSIX packaging.

## Layout

- `PuzzleGenerator/` — app project (`PuzzleGenerator.csproj`)
  - `App.xaml(.cs)` — entry point; statics `App.Window`, `App.DispatcherQueue`, `App.WindowHandle` for interop
  - `MainWindow.xaml(.cs)` — shell window (Mica backdrop, `TitleBar`, root `Frame`); keep it thin
  - `MainPage.xaml(.cs)` — primary page; add new UI as sibling pages, not in MainWindow
  - `ViewModels/` — view models using CommunityToolkit.Mvvm source generators

## Build

- `dotnet build PuzzleGenerator.slnx` (RuntimeIdentifier follows process architecture: win-arm64 on this machine)
- Platforms: x86, x64, ARM64

## Conventions

- MVVM only: no logic in code-behind beyond `InitializeComponent` and navigation glue
- ViewModels use `[ObservableProperty]` partial properties and `[RelayCommand]` (CommunityToolkit.Mvvm 8.4+)
- Prefer compiled `{x:Bind}` bindings over `{Binding}`
- Add unit tests under a `tests/` project when business logic is introduced (none exists yet)
- Scoped rules for XAML/UI work live in `.devin/rules/`

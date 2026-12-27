# PuzzleGenerator

WinUI 3 desktop app. .NET 10, Windows App SDK 1.8, single-project MSIX packaging.

## Layout

- `PuzzleGenerator/` — app project (`PuzzleGenerator.csproj`)
  - `App.xaml(.cs)` — entry point; statics `App.Window`, `App.DispatcherQueue`, `App.WindowHandle` for interop
  - `MainWindow.xaml(.cs)` — shell window (Mica backdrop, `TitleBar`, root `Frame`); keep it thin
  - `MainPage.xaml(.cs)` — primary page; add new UI as sibling pages (`Views/`), not in MainWindow
  - `Views/` — `HomePage`, `WordSearchPage`, `SodukoPage`, `RtfToPngPage`, `ImageEditorPage`, `SettingsPage`; each implements `ITitledPage` and gets a `Nav*Button` in `MainPage.xaml`
  - `Services/` — puzzle engines `WordSearchGenerator`, `SudokuGenerator` (dig-to-unique-solution; its `CountSolutions` solver uses fewest-candidates-first cell ordering — first-empty ordering is too slow for uniqueness proofs), image renderers `PuzzleImageRenderer`/`RtfImageRenderer`, and picker/settings services. `RtfImageRenderer` supports the common RTF subset (font/color tables, styles, sizes, paragraphs) rather than full RTF objects/images
  - `ViewModels/` — view models using CommunityToolkit.Mvvm source generators
- `UnitTestApp/` — MSTest project; runs via `dotnet test` or VS Test Explorer
- `GuiTestApp/` — packaged MSTest app for tests that need a real UI thread/visual tree. `[GuiTestMethod]` reports Inconclusive under `dotnet test` (no dispatcher in testhost); run tests via VS Test Explorer, or boot the harness with `dotnet run -p:Platform=x64`

## Build

- `dotnet build PuzzleGenerator.slnx -p:Platform=x64` — bare `dotnet build`/`dotnet test` selects ARM64 regardless of platform order and fails on this x64 machine
- Tests: `dotnet test PuzzleGenerator.slnx -p:Platform=x64` (testhost must match the installed x64 runtime)
- Do not mix platforms: `obj\<Platform>` trees accumulate generated `*.g.i.cs` files and every tree gets compiled together, producing duplicate `InitializeComponent` errors. Fix: delete both projects' `obj`/`bin` and rebuild for a single platform
- `PuzzleGenerator.csproj` sets `WindowsAppSdkDeploymentManagerInitialize=false` so its assembly loads in the unpackaged testhost; packaged runs don't need it
- Platforms: x86, x64, ARM64
- `Properties\PublishProfiles\win-<arch>.pubxml` sets `SelfContained=true`; without it the packaged app framework-depends on a shared runtime the packaged apphost can't resolve. Copy all three when adding a new app project
- Test apps pin `Microsoft.WindowsAppSDK` to match the app (1.8.260317003). WASDK 1.8 transitively resolves `Microsoft.Windows.SDK.BuildTools.MSIX` 1.7.20250829.1, whose packaging targets don't dedupe payload files — so test apps also pin `BuildTools.MSIX` 1.7.251221100 or the build fails APPX1101 on duplicate `resources.pri`
- GUI tests needing a UI thread go in `GuiTestApp/` with `[GuiTestMethod]`; `Utilities/` there has dispatcher + visual-tree helpers

## Conventions

- MVVM only: no logic in code-behind beyond `InitializeComponent` and navigation glue
- Navigate `ContentFrame` on `Loaded`, not in the page ctor — `App.Window` isn't assigned until `new MainWindow()` returns, so anything needing the window must wait for `Loaded`
- ViewModels use `[ObservableProperty]` partial properties and `[RelayCommand]` (CommunityToolkit.Mvvm 8.4+)
- Prefer compiled `{x:Bind}` bindings over `{Binding}`
- Theme resources are WinUI 3 names, not UWP — e.g. `SystemFillColorCriticalBrush` for error text (`TextErrorThemeBrush` is UWP-only and throws XamlParseException at page load). `Frame.Navigate` reports page-ctor failures via `NavigationFailed` (logged in `MainPage`), not `UnhandledException`
- `AppBarButton.Icon` needs a nested `<FontIcon Glyph="&#xE…;"/>` in WASDK 1.8: the `Icon="SymbolName"` string shortcut compiles but throws XamlParseException at page load, and a nested `<SymbolIcon>` crashes XamlCompiler pass2 silently
- Add unit tests in `UnitTestApp/` when business logic is introduced
- Window position/size persist via `Services/WindowPlacementService` (LocalSettings keys `WindowPosition*/WindowWidth/Height`); saved on `AppWindow.Changed`, restored in `OnLaunched` before `Activate`, skipped when off all displays
- Word Search Rows/Columns and the Include-words-in-PNG flag persist via `Services/WordSearchSettingsService` (LocalSettings `WordSearchRows/Columns/WordSearchIncludeWords`); the page passes `LocalSettings.Values` into the VM — same pattern for future persisted settings
- SplitView pane state persists via `Services/SplitViewSettingsService` (LocalSettings `SplitViewIsPaneOpen/SplitViewOpenPaneLength`); `MainPage` passes `LocalSettings.Values` into `MainPageViewModel`, which writes back from `OnIsPaneOpenChanged`/`OnOpenPaneLengthChanged`
- Soduko difficulty persists via `Services/SodukoSettingsService` (LocalSettings `SodukoDifficulty` int index); `SodukoPage` passes `LocalSettings.Values` into `SodukoPageViewModel`, which writes back from `OnDifficultyIndexChanged`
- Scoped rules for XAML/UI work live in `.devin/rules/`

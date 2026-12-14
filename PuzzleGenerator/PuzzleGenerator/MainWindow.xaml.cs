using Microsoft.UI.Xaml;
using PuzzleGenerator.Services;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace PuzzleGenerator
{
    /// <summary>
    /// The application window. This hosts a Frame that displays pages. Add your
    /// UI and logic to MainPage.xaml / MainPage.xaml.cs instead of here so you
    /// can use Page features such as navigation events and the Loaded lifecycle.
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            ExtendsContentIntoTitleBar = true;
            SetTitleBar(AppTitleBar);

            AppWindow.SetIcon("Assets/AppIcon.ico");

            AppWindow.Changed += (_, _) =>
                WindowPlacementService.Save(
                    this, Windows.Storage.ApplicationData.Current.LocalSettings.Values);

            // Navigate the root frame to the main page on startup.
            RootFrame.Navigate(typeof(MainPage));
        }

        /// <summary>
        /// Updates the window and title bar text to "<c>App name - Page name</c>".
        /// </summary>
        public void SetPageTitle(string pageTitle)
        {
            Title = AppTitleBar.Title = $"PuzzleGenerator - {pageTitle}";
        }
    }
}

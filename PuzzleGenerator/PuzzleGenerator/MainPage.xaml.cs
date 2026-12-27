using Microsoft.UI.Input;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Navigation;
using PuzzleGenerator.ViewModels;
using PuzzleGenerator.Views;
using Windows.System;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace PuzzleGenerator
{
    /// <summary>
    /// The main content page displayed inside the application window.
    /// </summary>
    public sealed partial class MainPage : Page
    {
        private const double PaneResizeKeyboardStep = 16;

        public MainPageViewModel ViewModel { get; }

        public MainPage()
        {
            ViewModel = new MainPageViewModel(
                Windows.Storage.ApplicationData.Current.LocalSettings.Values);
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(typeof(HomePage));
        }

        private void NavHomeButton_Click(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(typeof(HomePage));
        }

        private void NavWordSearchButton_Click(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(typeof(WordSearchPage));
        }

        private void NavSodukoButton_Click(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(typeof(SodukoPage));
        }

        private void NavRtfToPngButton_Click(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(typeof(RtfToPngPage));
        }

        private void NavImageEditorButton_Click(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(typeof(ImageEditorPage));
        }

        private void NavSettingsButton_Click(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(typeof(SettingsPage));
        }

        private void ContentFrame_NavigationFailed(object sender, NavigationFailedEventArgs e)
        {
            System.Diagnostics.Debug.WriteLine(e.Exception);
        }

        private void ContentFrame_Navigated(object sender, NavigationEventArgs e)
        {
            if (e.Content is ITitledPage page && App.Window is MainWindow window)
            {
                window.SetPageTitle(page.Title);
            }
        }

        private void PaneResizeHandle_ManipulationDelta(object sender, ManipulationDeltaRoutedEventArgs e)
        {
            if (!ViewModel.IsPaneOpen && e.Delta.Translation.X > 0)
            {
                ViewModel.IsPaneOpen = true;
            }
            ViewModel.ResizePane(e.Delta.Translation.X);
        }

        private void PaneResizeAccelerator_Invoked(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
        {
            double delta = sender.Key == VirtualKey.Right ? PaneResizeKeyboardStep : -PaneResizeKeyboardStep;
            if (delta > 0 && !ViewModel.IsPaneOpen)
            {
                ViewModel.IsPaneOpen = true;
            }
            ViewModel.ResizePane(delta);
            args.Handled = true;
        }

        private void PaneResizeHandle_PointerEntered(object sender, PointerRoutedEventArgs e)
        {
            ProtectedCursor = InputSystemCursor.Create(InputSystemCursorShape.SizeWestEast);
        }

        private void PaneResizeHandle_PointerExited(object sender, PointerRoutedEventArgs e)
        {
            ProtectedCursor = InputSystemCursor.Create(InputSystemCursorShape.Arrow);
        }
    }
}

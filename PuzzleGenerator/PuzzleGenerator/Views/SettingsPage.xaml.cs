using Microsoft.UI.Xaml.Controls;
using PuzzleGenerator.ViewModels;

namespace PuzzleGenerator.Views
{
    /// <summary>
    /// The Settings page shown inside the main page's content frame.
    /// </summary>
    public sealed partial class SettingsPage : Page, ITitledPage
    {
        public SettingsPageViewModel ViewModel { get; } = new();

        public string Title => ViewModel.Title;

        public SettingsPage()
        {
            InitializeComponent();
        }
    }
}

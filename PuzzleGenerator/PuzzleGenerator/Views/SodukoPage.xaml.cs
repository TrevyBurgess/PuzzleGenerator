using Microsoft.UI.Xaml.Controls;
using PuzzleGenerator.ViewModels;

namespace PuzzleGenerator.Views
{
    /// <summary>
    /// The Soduko page shown inside the main page's content frame.
    /// </summary>
    public sealed partial class SodukoPage : Page, ITitledPage
    {
        public SodukoPageViewModel ViewModel { get; }

        public SodukoPage()
        {
            ViewModel = new SodukoPageViewModel(
                settings: Windows.Storage.ApplicationData.Current.LocalSettings.Values);
            InitializeComponent();
        }

        public string Title => ViewModel.Title;
    }
}

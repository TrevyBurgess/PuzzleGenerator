using Microsoft.UI.Xaml.Controls;
using PuzzleGenerator.ViewModels;

namespace PuzzleGenerator.Views
{
    /// <summary>
    /// The Soduko page shown inside the main page's content frame.
    /// </summary>
    public sealed partial class SodukoPage : Page, ITitledPage
    {
        public SodukoPageViewModel ViewModel { get; } = new();

        public string Title => ViewModel.Title;

        public SodukoPage()
        {
            InitializeComponent();
        }
    }
}

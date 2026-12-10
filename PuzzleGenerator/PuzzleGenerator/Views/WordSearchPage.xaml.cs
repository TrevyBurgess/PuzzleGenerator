using Microsoft.UI.Xaml.Controls;
using PuzzleGenerator.ViewModels;

namespace PuzzleGenerator.Views
{
    /// <summary>
    /// The Word Search page shown inside the main page's content frame.
    /// </summary>
    public sealed partial class WordSearchPage : Page, ITitledPage
    {
        public WordSearchPageViewModel ViewModel { get; } = new();

        public string Title => ViewModel.Title;

        public WordSearchPage()
        {
            InitializeComponent();
        }
    }
}

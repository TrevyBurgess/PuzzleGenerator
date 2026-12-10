using Microsoft.UI.Xaml.Controls;
using PuzzleGenerator.ViewModels;

namespace PuzzleGenerator.Views
{
    /// <summary>
    /// The Home page shown inside the main page's content frame.
    /// </summary>
    public sealed partial class HomePage : Page, ITitledPage
    {
        public HomePageViewModel ViewModel { get; } = new();

        public string Title => ViewModel.Title;

        public HomePage()
        {
            InitializeComponent();
        }
    }
}

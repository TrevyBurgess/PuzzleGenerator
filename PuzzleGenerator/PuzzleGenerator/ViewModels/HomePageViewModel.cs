using CommunityToolkit.Mvvm.ComponentModel;
using PuzzleGenerator.Models;

namespace PuzzleGenerator.ViewModels
{
    /// <summary>
    /// ViewModel for the Home page.
    /// </summary>
    public partial class HomePageViewModel : ObservableObject
    {
        private readonly HomePageModel _model = new();

        public string Title => _model.Title;

        public string Greeting => _model.Greeting;
    }
}

using CommunityToolkit.Mvvm.ComponentModel;
using PuzzleGenerator.Models;

namespace PuzzleGenerator.ViewModels
{
    /// <summary>
    /// ViewModel for the Settings page.
    /// </summary>
    public partial class SettingsPageViewModel : ObservableObject
    {
        private readonly SettingsPageModel _model = new();

        public string Title => _model.Title;
    }
}

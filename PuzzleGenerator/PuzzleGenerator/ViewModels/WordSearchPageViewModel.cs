using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PuzzleGenerator.Models;
using PuzzleGenerator.Services;

namespace PuzzleGenerator.ViewModels
{
    /// <summary>
    /// ViewModel for the Word Search page.
    /// </summary>
    public partial class WordSearchPageViewModel : ObservableObject
    {
        private readonly WordSearchPageModel _model = new();
        private readonly WordSearchGenerator _generator = new();

        public WordSearchPageViewModel()
        {
            WordsText = _model.WordsText;
            Rows = _model.DefaultRows;
            Columns = _model.DefaultColumns;
        }

        public string Title => _model.Title;

        public double MinimumGridSize => _model.MinimumGridSize;

        public double MaximumGridSize => _model.MaximumGridSize;

        [ObservableProperty]
        public partial string WordsText { get; set; } = string.Empty;

        [ObservableProperty]
        public partial double Rows { get; set; }

        [ObservableProperty]
        public partial double Columns { get; set; }

        [ObservableProperty]
        public partial string PuzzleText { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string ErrorMessage { get; set; } = string.Empty;

        [RelayCommand]
        private void Generate()
        {
            try
            {
                var grid = _generator.Generate(WordsText, (int)Rows, (int)Columns);
                PuzzleText = WordSearchGenerator.ToText(grid);
                ErrorMessage = string.Empty;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                ErrorMessage = ex.Message;
            }
        }
    }
}

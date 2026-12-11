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
        private readonly ITextFilePicker _filePicker;

        public WordSearchPageViewModel(ITextFilePicker? filePicker = null)
        {
            _filePicker = filePicker ?? new TextFilePicker();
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
        [NotifyPropertyChangedFor(nameof(WordListVisibility))]
        public partial string WordListText { get; set; } = string.Empty;

        public Microsoft.UI.Xaml.Visibility WordListVisibility =>
            string.IsNullOrEmpty(WordListText)
                ? Microsoft.UI.Xaml.Visibility.Collapsed
                : Microsoft.UI.Xaml.Visibility.Visible;

        [ObservableProperty]
        public partial string ErrorMessage { get; set; } = string.Empty;

        [RelayCommand]
        private async Task LoadWordsAsync()
        {
            try
            {
                var text = await _filePicker.PickTextFileAsync();
                if (text is not null)
                {
                    WordsText = text;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                ErrorMessage = $"Could not load words: {ex.Message}";
            }
        }

        [RelayCommand]
        private async Task SaveWordsAsync()
        {
            try
            {
                await _filePicker.SaveTextFileAsync(WordsText);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                ErrorMessage = $"Could not save words: {ex.Message}";
            }
        }

        [RelayCommand]
        private void Generate()
        {
            try
            {
                var puzzle = _generator.Generate(WordsText, (int)Rows, (int)Columns);
                PuzzleText = WordSearchGenerator.ToText(puzzle.Grid);
                WordListText = string.Join(", ", puzzle.Words);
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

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
        private readonly IFilePicker _filePicker;
        private readonly IDictionary<string, object>? _settings;
        private WordSearchResult? _puzzle;

        public WordSearchPageViewModel(IFilePicker? filePicker = null, IDictionary<string, object>? settings = null)
        {
            _filePicker = filePicker ?? new FilePicker();
            _settings = settings;
            WordsText = _model.WordsText;
            if (settings is not null
                && WordSearchSettingsService.TryRead(settings, out int rows, out int columns))
            {
                Rows = Math.Clamp(rows, (int)MinimumGridSize, (int)MaximumGridSize);
                Columns = Math.Clamp(columns, (int)MinimumGridSize, (int)MaximumGridSize);
            }
            else
            {
                Rows = _model.DefaultRows;
                Columns = _model.DefaultColumns;
            }
            if (settings is not null
                && WordSearchSettingsService.TryReadIncludeWords(settings, out bool includeWords))
            {
                IncludeWords = includeWords;
            }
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
        [NotifyCanExecuteChangedFor(nameof(SavePngCommand))]
        public partial bool HasPuzzle { get; set; }

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(WordListVisibility))]
        public partial IReadOnlyList<IReadOnlyList<string>> WordListColumns { get; set; } = [];

        public Microsoft.UI.Xaml.Visibility WordListVisibility =>
            WordListColumns.Count == 0
                ? Microsoft.UI.Xaml.Visibility.Collapsed
                : Microsoft.UI.Xaml.Visibility.Visible;

        [ObservableProperty]
        public partial string ErrorMessage { get; set; } = string.Empty;

        [ObservableProperty]
        public partial bool IncludeWords { get; set; }

        partial void OnIncludeWordsChanged(bool value)
        {
            if (_settings is not null)
            {
                WordSearchSettingsService.WriteIncludeWords(_settings, value);
            }
        }

        partial void OnRowsChanged(double value) => SaveDimensions();

        partial void OnColumnsChanged(double value) => SaveDimensions();

        private void SaveDimensions()
        {
            if (_settings is not null)
            {
                WordSearchSettingsService.Write(_settings, (int)Rows, (int)Columns);
            }
        }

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

        [RelayCommand(CanExecute = nameof(HasPuzzle))]
        private async Task SavePngAsync()
        {
            try
            {
                await _filePicker.SavePngFileAsync(PuzzleImageRenderer.RenderPng(
                    _puzzle!, includeWords: IncludeWords, wordsPerColumn: _model.WordsPerColumn));
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                ErrorMessage = $"Could not save the puzzle image: {ex.Message}";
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
                WordListColumns = puzzle.Words
                    .Chunk(_model.WordsPerColumn)
                    .Select(chunk => (IReadOnlyList<string>)chunk)
                    .ToArray();
                _puzzle = puzzle;
                HasPuzzle = true;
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

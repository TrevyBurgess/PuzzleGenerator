using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PuzzleGenerator.Models;
using PuzzleGenerator.Services;

namespace PuzzleGenerator.ViewModels
{
    /// <summary>
    /// ViewModel for the Soduko page.
    /// </summary>
    public partial class SodukoPageViewModel : ObservableObject
    {
        private readonly SodukoPageModel _model = new();
        private readonly SudokuGenerator _generator = new();
        private readonly PuzzleImageRenderer _imageRenderer = new();
        private readonly IFilePicker _filePicker;
        private SudokuResult? _puzzle;
        private readonly IDictionary<string, object>? _settings;

        public SodukoPageViewModel(IFilePicker? filePicker = null, IDictionary<string, object>? settings = null)
        {
            _filePicker = filePicker ?? new FilePicker();
            _settings = settings;
            DifficultyIndex = settings is not null
                && SodukoSettingsService.TryRead(settings, out int difficultyIndex)
                    ? Math.Clamp(difficultyIndex, 0, _model.Difficulties.Count - 1)
                    : _model.DefaultDifficultyIndex;
        }

        public string Title => _model.Title;

        public IReadOnlyList<string> Difficulties => _model.Difficulties;

        /// <summary>Index into <see cref="Difficulties"/>, matching <see cref="SudokuDifficulty"/> order.</summary>
        [ObservableProperty]
        public partial int DifficultyIndex { get; set; }

        partial void OnDifficultyIndexChanged(int value)
        {
            if (_settings is not null)
            {
                SodukoSettingsService.Write(_settings, value);
            }
        }

        [ObservableProperty]
        public partial string PuzzleText { get; set; } = string.Empty;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(SavePngCommand))]
        public partial bool HasPuzzle { get; set; }

        [ObservableProperty]
        public partial string ErrorMessage { get; set; } = string.Empty;

        [RelayCommand]
        private void Generate()
        {
            try
            {
                var puzzle = _generator.Generate((SudokuDifficulty)DifficultyIndex);
                PuzzleText = SudokuGenerator.ToText(puzzle.Puzzle);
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

        [RelayCommand(CanExecute = nameof(HasPuzzle))]
        private async Task SavePngAsync()
        {
            try
            {
                await _filePicker.SavePngFileAsync(_imageRenderer.RenderPng(_puzzle!));
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                ErrorMessage = $"Could not save the puzzle image: {ex.Message}";
            }
        }
    }
}

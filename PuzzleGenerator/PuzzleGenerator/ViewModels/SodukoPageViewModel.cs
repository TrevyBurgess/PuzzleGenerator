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

        public SodukoPageViewModel(IFilePicker? filePicker = null)
        {
            _filePicker = filePicker ?? new FilePicker();
        }

        public string Title => _model.Title;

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
                var puzzle = _generator.Generate();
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

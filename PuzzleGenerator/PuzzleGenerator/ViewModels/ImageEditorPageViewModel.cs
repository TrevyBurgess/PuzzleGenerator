using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PuzzleGenerator.Models;
using PuzzleGenerator.Services;

namespace PuzzleGenerator.ViewModels
{
    /// <summary>
    /// ViewModel for the Image Editor page.
    /// </summary>
    public partial class ImageEditorPageViewModel : ObservableObject
    {
        private readonly ImageEditorPageModel _model = new();
        private readonly IFilePicker _filePicker;
        private readonly Stack<(byte[] Data, string Name)> _undoStack = new();
        private readonly Stack<(byte[] Data, string Name)> _redoStack = new();

        public ImageEditorPageViewModel(IFilePicker? filePicker = null)
        {
            _filePicker = filePicker ?? new FilePicker();
        }

        public string Title => _model.Title;

        /// <summary>The loaded image's bytes; the view decodes and draws them on the canvas.</summary>
        [ObservableProperty]
        public partial byte[]? ImageData { get; set; }

        /// <summary>Display name of the loaded file, or empty when nothing is loaded.</summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(FileNameVisibility))]
        public partial string FileName { get; set; } = string.Empty;

        public Microsoft.UI.Xaml.Visibility FileNameVisibility =>
            string.IsNullOrEmpty(FileName)
                ? Microsoft.UI.Xaml.Visibility.Collapsed
                : Microsoft.UI.Xaml.Visibility.Visible;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(SaveImageCommand))]
        [NotifyCanExecuteChangedFor(nameof(RemoveBackgroundCommand))]
        public partial bool HasImage { get; set; }

        [ObservableProperty]
        public partial string ErrorMessage { get; set; } = string.Empty;

        /// <summary>True when there is an earlier image state to return to.</summary>
        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(UndoCommand))]
        public partial bool CanUndo { get; set; }

        /// <summary>True when an undone edit can be re-applied.</summary>
        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(RedoCommand))]
        public partial bool CanRedo { get; set; }

        [RelayCommand(CanExecute = nameof(HasImage))]
        private async Task SaveImageAsync()
        {
            try
            {
                var suggestedName = System.IO.Path.GetFileNameWithoutExtension(FileName);
                var extension = System.IO.Path.GetExtension(FileName);
                if (string.IsNullOrEmpty(extension))
                {
                    extension = ".png";
                }
                await _filePicker.SaveImageFileAsync(
                    ImageData!, string.IsNullOrEmpty(suggestedName) ? "image" : suggestedName, extension);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                ErrorMessage = $"Could not save the image: {ex.Message}";
            }
        }

        [RelayCommand(CanExecute = nameof(HasImage))]
        private void RemoveBackground()
        {
            try
            {
                _undoStack.Push((ImageData!, FileName));
                _redoStack.Clear();
                ImageData = ImageBackgroundRemover.RemoveBackground(ImageData!);
                FileName = System.IO.Path.ChangeExtension(FileName, ".png");
                ErrorMessage = string.Empty;
                CanUndo = true;
                CanRedo = false;
            }
            catch (Exception ex)
            {
                _undoStack.Pop();
                Debug.WriteLine(ex);
                ErrorMessage = $"Could not remove the background: {ex.Message}";
            }
        }

        [RelayCommand(CanExecute = nameof(CanUndo))]
        private void Undo()
        {
            _redoStack.Push((ImageData!, FileName));
            var (data, name) = _undoStack.Pop();
            ImageData = data;
            FileName = name;
            CanUndo = _undoStack.Count > 0;
            CanRedo = true;
        }

        [RelayCommand(CanExecute = nameof(CanRedo))]
        private void Redo()
        {
            _undoStack.Push((ImageData!, FileName));
            var (data, name) = _redoStack.Pop();
            ImageData = data;
            FileName = name;
            CanUndo = true;
            CanRedo = _redoStack.Count > 0;
        }

        [RelayCommand]
        private async Task LoadImageAsync()
        {
            try
            {
                var picked = await _filePicker.PickImageFileAsync();
                if (picked is not null)
                {
                    FileName = picked.Value.Name;
                    ImageData = picked.Value.Data;
                    HasImage = true;
                    ErrorMessage = string.Empty;
                    _undoStack.Clear();
                    _redoStack.Clear();
                    CanUndo = false;
                    CanRedo = false;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                ErrorMessage = $"Could not load the image file: {ex.Message}";
            }
        }
    }
}

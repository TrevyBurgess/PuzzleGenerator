using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PuzzleGenerator.Models;
using PuzzleGenerator.Services;

namespace PuzzleGenerator.ViewModels
{
    /// <summary>
    /// ViewModel for the RTF to PNG page.
    /// </summary>
    public partial class RtfToPngPageViewModel : ObservableObject
    {
        private readonly RtfToPngPageModel _model = new();
        private readonly RtfImageRenderer _rtfRenderer = new();
        private readonly IFilePicker _filePicker;

        public RtfToPngPageViewModel(IFilePicker? filePicker = null)
        {
            _filePicker = filePicker ?? new FilePicker();
        }

        public string Title => _model.Title;

        /// <summary>The loaded RTF markup; the view renders it via RichEditBox.</summary>
        [ObservableProperty]
        public partial string RtfText { get; set; } = string.Empty;

        /// <summary>Display name of the loaded file, or empty when nothing is loaded.</summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(FileNameVisibility))]
        public partial string FileName { get; set; } = string.Empty;

        public Microsoft.UI.Xaml.Visibility FileNameVisibility =>
            string.IsNullOrEmpty(FileName)
                ? Microsoft.UI.Xaml.Visibility.Collapsed
                : Microsoft.UI.Xaml.Visibility.Visible;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(GeneratePngCommand))]
        public partial bool HasDocument { get; set; }

        [ObservableProperty]
        public partial string ErrorMessage { get; set; } = string.Empty;

        [RelayCommand]
        private async Task LoadRtfAsync()
        {
            try
            {
                var picked = await _filePicker.PickRtfFileAsync();
                if (picked is not null)
                {
                    FileName = picked.Value.Name;
                    RtfText = picked.Value.Text;
                    HasDocument = true;
                    ErrorMessage = string.Empty;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                ErrorMessage = $"Could not load the RTF file: {ex.Message}";
            }
        }

        [RelayCommand(CanExecute = nameof(HasDocument))]
        private async Task GeneratePngAsync()
        {
            try
            {
                await _filePicker.SavePngFileAsync(_rtfRenderer.RenderPng(RtfText));
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                ErrorMessage = $"Could not save the PNG: {ex.Message}";
            }
        }
    }
}

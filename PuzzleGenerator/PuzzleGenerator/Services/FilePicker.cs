using Windows.Storage;
using Windows.Storage.Pickers;
using WinRT.Interop;

namespace PuzzleGenerator.Services
{
    /// <summary>
    /// Picks files with <see cref="FileOpenPicker"/>/<see cref="FileSavePicker"/> and
    /// reads or writes their contents.
    /// </summary>
    public class FilePicker : IFilePicker
    {
        public async Task<string?> PickTextFileAsync()
        {
            var picker = new FileOpenPicker
            {
                ViewMode = PickerViewMode.List,
                SuggestedStartLocation = PickerLocationId.DocumentsLibrary,
            };
            picker.FileTypeFilter.Add(".txt");
            InitializeWithWindow.Initialize(picker, App.WindowHandle);
            var file = await picker.PickSingleFileAsync();
            return file is null ? null : await FileIO.ReadTextAsync(file);
        }

        public async Task<(string Name, string Text)?> PickRtfFileAsync()
        {
            var picker = new FileOpenPicker
            {
                ViewMode = PickerViewMode.List,
                SuggestedStartLocation = PickerLocationId.DocumentsLibrary,
            };
            picker.FileTypeFilter.Add(".rtf");
            InitializeWithWindow.Initialize(picker, App.WindowHandle);
            var file = await picker.PickSingleFileAsync();
            return file is null ? null : (file.Name, await FileIO.ReadTextAsync(file));
        }

        public async Task<bool> SaveTextFileAsync(string text)
        {
            var picker = new FileSavePicker
            {
                SuggestedStartLocation = PickerLocationId.DocumentsLibrary,
                SuggestedFileName = "words",
            };
            picker.FileTypeChoices.Add("Text file", [".txt"]);
            InitializeWithWindow.Initialize(picker, App.WindowHandle);
            var file = await picker.PickSaveFileAsync();
            if (file is null)
            {
                return false;
            }
            await FileIO.WriteTextAsync(file, text);
            return true;
        }

        public async Task<bool> SavePngFileAsync(byte[] pngData)
        {
            var picker = new FileSavePicker
            {
                SuggestedStartLocation = PickerLocationId.DocumentsLibrary,
                SuggestedFileName = "puzzle",
            };
            picker.FileTypeChoices.Add("PNG image", [".png"]);
            InitializeWithWindow.Initialize(picker, App.WindowHandle);
            var file = await picker.PickSaveFileAsync();
            if (file is null)
            {
                return false;
            }
            await FileIO.WriteBytesAsync(file, pngData);
            return true;
        }
    }
}

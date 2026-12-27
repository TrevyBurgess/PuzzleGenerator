using System.Runtime.InteropServices.WindowsRuntime;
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

        public async Task<(string Name, byte[] Data)?> PickImageFileAsync()
        {
            var picker = new FileOpenPicker
            {
                ViewMode = PickerViewMode.Thumbnail,
                SuggestedStartLocation = PickerLocationId.PicturesLibrary,
            };
            foreach (var extension in new[] { ".png", ".jpg", ".jpeg", ".bmp", ".gif", ".webp" })
            {
                picker.FileTypeFilter.Add(extension);
            }
            InitializeWithWindow.Initialize(picker, App.WindowHandle);
            var file = await picker.PickSingleFileAsync();
            if (file is null)
            {
                return null;
            }
            var buffer = await FileIO.ReadBufferAsync(file);
            return (file.Name, buffer.ToArray());
        }

        public async Task<bool> SaveImageFileAsync(byte[] imageData, string suggestedName, string extension)
        {
            var picker = new FileSavePicker
            {
                SuggestedStartLocation = PickerLocationId.PicturesLibrary,
                SuggestedFileName = suggestedName,
            };
            var type = extension.TrimStart('.').ToUpperInvariant();
            picker.FileTypeChoices.Add($"{type} image", [extension]);
            InitializeWithWindow.Initialize(picker, App.WindowHandle);
            var file = await picker.PickSaveFileAsync();
            if (file is null)
            {
                return false;
            }
            await FileIO.WriteBytesAsync(file, imageData);
            return true;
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

using PuzzleGenerator.Services;
using PuzzleGenerator.ViewModels;

namespace UnitTestApp
{
    [TestClass]
    public class ImageEditorPageViewModelTests
    {
        private static readonly byte[] s_pngBytes = MakePng();

        [TestMethod]
        public void Title_ReturnsImageEditor()
        {
            var viewModel = new ImageEditorPageViewModel();

            Assert.AreEqual("Image Editor", viewModel.Title);
        }

        [TestMethod]
        public async Task LoadImageCommand_FilePicked_SetsNameAndData()
        {
            var viewModel = new ImageEditorPageViewModel(new StubFilePicker(("photo.png", s_pngBytes)));

            await viewModel.LoadImageCommand.ExecuteAsync(null);

            Assert.AreEqual("photo.png", viewModel.FileName);
            Assert.AreSequenceEqual(s_pngBytes, viewModel.ImageData);
            Assert.IsTrue(viewModel.HasImage);
            Assert.IsTrue(string.IsNullOrEmpty(viewModel.ErrorMessage));
        }

        [TestMethod]
        public async Task LoadImageCommand_Cancelled_KeepsState()
        {
            var viewModel = new ImageEditorPageViewModel(new StubFilePicker(((string Name, byte[] Data)?)null))
            {
                FileName = "old.png"
            };

            await viewModel.LoadImageCommand.ExecuteAsync(null);

            Assert.AreEqual("old.png", viewModel.FileName);
            Assert.IsNull(viewModel.ImageData);
            Assert.IsFalse(viewModel.HasImage);
        }

        [TestMethod]
        public async Task LoadImageCommand_PickerThrows_SetsErrorMessage()
        {
            var viewModel = new ImageEditorPageViewModel(new StubFilePicker(new IOException("disk gone")));

            await viewModel.LoadImageCommand.ExecuteAsync(null);

            Assert.IsFalse(string.IsNullOrWhiteSpace(viewModel.ErrorMessage));
        }

        [TestMethod]
        public void FileNameVisibility_HiddenUntilFileLoaded()
        {
            var viewModel = new ImageEditorPageViewModel(new StubFilePicker(((string Name, byte[] Data)?)null));

            Assert.AreEqual(Microsoft.UI.Xaml.Visibility.Collapsed, viewModel.FileNameVisibility);

            viewModel.FileName = "photo.png";

            Assert.AreEqual(Microsoft.UI.Xaml.Visibility.Visible, viewModel.FileNameVisibility);
        }

        [TestMethod]
        public void SaveImageCommand_BeforeLoad_IsDisabled()
        {
            var viewModel = new ImageEditorPageViewModel(new StubFilePicker(((string Name, byte[] Data)?)null));

            Assert.IsFalse(viewModel.SaveImageCommand.CanExecute(null));
        }

        [TestMethod]
        public async Task SaveImageCommand_AfterLoad_SavesBytesWithOriginalNameAndExtension()
        {
            var picker = new StubFilePicker(("photo.png", s_pngBytes));
            var viewModel = new ImageEditorPageViewModel(picker);
            await viewModel.LoadImageCommand.ExecuteAsync(null);

            Assert.IsTrue(viewModel.SaveImageCommand.CanExecute(null));
            await viewModel.SaveImageCommand.ExecuteAsync(null);

            Assert.AreSequenceEqual(s_pngBytes, picker.SavedImage);
            Assert.AreEqual("photo", picker.SavedImageName);
            Assert.AreEqual(".png", picker.SavedImageExtension);
            Assert.IsTrue(string.IsNullOrEmpty(viewModel.ErrorMessage));
        }

        [TestMethod]
        public async Task SaveImageCommand_PickerThrows_SetsErrorMessage()
        {
            var picker = new StubFilePicker(("photo.png", s_pngBytes)) { SaveException = new IOException("disk gone") };
            var viewModel = new ImageEditorPageViewModel(picker);
            await viewModel.LoadImageCommand.ExecuteAsync(null);

            await viewModel.SaveImageCommand.ExecuteAsync(null);

            Assert.IsFalse(string.IsNullOrWhiteSpace(viewModel.ErrorMessage));
        }

        [TestMethod]
        public void RemoveBackgroundCommand_BeforeLoad_IsDisabled()
        {
            var viewModel = new ImageEditorPageViewModel(new StubFilePicker(((string Name, byte[] Data)?)null));

            Assert.IsFalse(viewModel.RemoveBackgroundCommand.CanExecute(null));
        }

        [TestMethod]
        public async Task RemoveBackgroundCommand_AfterLoad_ReplacesImageWithTransparentPng()
        {
            var picker = new StubFilePicker(("photo.jpg", MakePng()));
            var viewModel = new ImageEditorPageViewModel(picker);
            await viewModel.LoadImageCommand.ExecuteAsync(null);

            Assert.IsTrue(viewModel.RemoveBackgroundCommand.CanExecute(null));
            viewModel.RemoveBackgroundCommand.Execute(null);

            Assert.IsNotNull(viewModel.ImageData);
            Assert.AreEqual(0x89, viewModel.ImageData[0]);
            Assert.AreEqual((byte)'P', viewModel.ImageData[1]);
            Assert.AreEqual("photo.png", viewModel.FileName);
            Assert.IsTrue(string.IsNullOrEmpty(viewModel.ErrorMessage));
        }

        [TestMethod]
        public void UndoRedo_BeforeAnyEdit_AreDisabled()
        {
            var viewModel = new ImageEditorPageViewModel(new StubFilePicker(((string Name, byte[] Data)?)null));

            Assert.IsFalse(viewModel.UndoCommand.CanExecute(null));
            Assert.IsFalse(viewModel.RedoCommand.CanExecute(null));
        }

        [TestMethod]
        public async Task Undo_AfterEdit_RestoresOriginalImageAndName()
        {
            var original = MakePng();
            var viewModel = new ImageEditorPageViewModel(new StubFilePicker(("photo.jpg", original)));
            await viewModel.LoadImageCommand.ExecuteAsync(null);
            viewModel.RemoveBackgroundCommand.Execute(null);
            Assert.IsTrue(viewModel.UndoCommand.CanExecute(null));

            viewModel.UndoCommand.Execute(null);

            Assert.AreSequenceEqual(original, viewModel.ImageData);
            Assert.AreEqual("photo.jpg", viewModel.FileName);
            Assert.IsFalse(viewModel.UndoCommand.CanExecute(null));
            Assert.IsTrue(viewModel.RedoCommand.CanExecute(null));
        }

        [TestMethod]
        public async Task Redo_AfterUndo_ReappliesEdit()
        {
            var viewModel = new ImageEditorPageViewModel(new StubFilePicker(("photo.jpg", MakePng())));
            await viewModel.LoadImageCommand.ExecuteAsync(null);
            viewModel.RemoveBackgroundCommand.Execute(null);
            var edited = viewModel.ImageData;
            viewModel.UndoCommand.Execute(null);

            viewModel.RedoCommand.Execute(null);

            Assert.AreSequenceEqual(edited, viewModel.ImageData);
            Assert.AreEqual("photo.png", viewModel.FileName);
            Assert.IsTrue(viewModel.UndoCommand.CanExecute(null));
            Assert.IsFalse(viewModel.RedoCommand.CanExecute(null));
        }

        [TestMethod]
        public async Task EditAfterUndo_ClearsRedoStack()
        {
            var viewModel = new ImageEditorPageViewModel(new StubFilePicker(("photo.jpg", MakePng())));
            await viewModel.LoadImageCommand.ExecuteAsync(null);
            viewModel.RemoveBackgroundCommand.Execute(null);
            viewModel.UndoCommand.Execute(null);

            viewModel.RemoveBackgroundCommand.Execute(null);

            Assert.IsFalse(viewModel.RedoCommand.CanExecute(null));
        }

        [TestMethod]
        public async Task LoadImage_ClearsHistory()
        {
            var viewModel = new ImageEditorPageViewModel(new StubFilePicker(("a.png", MakePng())));
            await viewModel.LoadImageCommand.ExecuteAsync(null);
            viewModel.RemoveBackgroundCommand.Execute(null);
            Assert.IsTrue(viewModel.UndoCommand.CanExecute(null));

            await viewModel.LoadImageCommand.ExecuteAsync(null);

            Assert.IsFalse(viewModel.UndoCommand.CanExecute(null));
            Assert.IsFalse(viewModel.RedoCommand.CanExecute(null));
        }

        [TestMethod]
        public async Task FailedEdit_DoesNotPushHistory()
        {
            var picker = new StubFilePicker(("bad.png", new byte[] { 1, 2, 3 }));
            var viewModel = new ImageEditorPageViewModel(picker);
            await viewModel.LoadImageCommand.ExecuteAsync(null);

            viewModel.RemoveBackgroundCommand.Execute(null);

            Assert.IsFalse(string.IsNullOrWhiteSpace(viewModel.ErrorMessage));
            Assert.IsFalse(viewModel.UndoCommand.CanExecute(null));
        }

        [TestMethod]
        public async Task ResizeImage_AfterLoad_ResizesAndPushesHistory()
        {
            var original = MakePng();
            var viewModel = new ImageEditorPageViewModel(new StubFilePicker(("photo.jpg", original)));
            await viewModel.LoadImageCommand.ExecuteAsync(null);

            viewModel.ResizeImage(6, 2);

            Assert.AreEqual((6, 2), ImageResizer.GetDimensions(viewModel.ImageData!));
            Assert.AreEqual(6, viewModel.ImageWidth);
            Assert.AreEqual(2, viewModel.ImageHeight);
            Assert.AreEqual("photo.png", viewModel.FileName);
            Assert.IsTrue(viewModel.UndoCommand.CanExecute(null));
            Assert.IsTrue(string.IsNullOrEmpty(viewModel.ErrorMessage));

            viewModel.UndoCommand.Execute(null);

            Assert.AreSequenceEqual(original, viewModel.ImageData);
            Assert.AreEqual("photo.jpg", viewModel.FileName);
        }

        [TestMethod]
        public async Task ResizeImage_InvalidSize_SetsErrorAndKeepsImage()
        {
            var original = MakePng();
            var viewModel = new ImageEditorPageViewModel(new StubFilePicker(("photo.png", original)));
            await viewModel.LoadImageCommand.ExecuteAsync(null);

            viewModel.ResizeImage(0, 0);

            Assert.AreSequenceEqual(original, viewModel.ImageData);
            Assert.IsFalse(string.IsNullOrWhiteSpace(viewModel.ErrorMessage));
            Assert.IsFalse(viewModel.UndoCommand.CanExecute(null));
        }

        [TestMethod]
        public async Task LoadImage_SetsDimensions()
        {
            var viewModel = new ImageEditorPageViewModel(new StubFilePicker(("photo.png", MakePng())));
            await viewModel.LoadImageCommand.ExecuteAsync(null);

            Assert.AreEqual(4, viewModel.ImageWidth);
            Assert.AreEqual(4, viewModel.ImageHeight);
        }

        [TestMethod]
        public async Task FillAt_NotArmed_DoesNothing()
        {
            var original = MakePng();
            var viewModel = new ImageEditorPageViewModel(new StubFilePicker(("photo.png", original)));
            await viewModel.LoadImageCommand.ExecuteAsync(null);

            viewModel.FillAt(1, 1);

            Assert.AreSequenceEqual(original, viewModel.ImageData);
            Assert.IsFalse(viewModel.UndoCommand.CanExecute(null));
        }

        [TestMethod]
        public async Task FillAt_Armed_FillsRegionAndPushesHistory()
        {
            var original = MakePng();
            var viewModel = new ImageEditorPageViewModel(new StubFilePicker(("photo.jpg", original)))
            {
                IsFillMode = true,
                FillColor = Windows.UI.Color.FromArgb(255, 0, 0, 255)
            };
            await viewModel.LoadImageCommand.ExecuteAsync(null);

            viewModel.FillAt(0, 0);

            using var result = new System.Drawing.Bitmap(new MemoryStream(viewModel.ImageData!));
            Assert.AreEqual(System.Drawing.Color.Blue.ToArgb(), result.GetPixel(0, 0).ToArgb());
            Assert.AreEqual("photo.png", viewModel.FileName);
            Assert.IsTrue(viewModel.UndoCommand.CanExecute(null));

            viewModel.UndoCommand.Execute(null);

            Assert.AreSequenceEqual(original, viewModel.ImageData);
            Assert.AreEqual("photo.jpg", viewModel.FileName);
        }

        [TestMethod]
        public async Task FillAt_OutOfBounds_SetsErrorAndKeepsImage()
        {
            var original = MakePng();
            var viewModel = new ImageEditorPageViewModel(new StubFilePicker(("photo.png", original)))
            {
                IsFillMode = true
            };
            await viewModel.LoadImageCommand.ExecuteAsync(null);

            viewModel.FillAt(99, 99);

            Assert.AreSequenceEqual(original, viewModel.ImageData);
            Assert.IsFalse(string.IsNullOrWhiteSpace(viewModel.ErrorMessage));
            Assert.IsFalse(viewModel.UndoCommand.CanExecute(null));
        }

        private static byte[] MakePng()
        {
            using var bitmap = new System.Drawing.Bitmap(4, 4);
            using var graphics = System.Drawing.Graphics.FromImage(bitmap);
            graphics.Clear(System.Drawing.Color.White);
            using var stream = new MemoryStream();
            bitmap.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
            return stream.ToArray();
        }

        private sealed class StubFilePicker : IFilePicker
        {
            private readonly (string Name, byte[] Data)? _image;
            private readonly Exception? _exception;

            public StubFilePicker((string Name, byte[] Data)? image) => _image = image;

            public StubFilePicker(Exception exception) => _exception = exception;

            public Task<string?> PickTextFileAsync() =>
                _exception is not null ? Task.FromException<string?>(_exception) : Task.FromResult<string?>(null);

            public Task<(string Name, string Text)?> PickRtfFileAsync() =>
                _exception is not null
                    ? Task.FromException<(string Name, string Text)?>(_exception)
                    : Task.FromResult<(string Name, string Text)?>(null);

            public Task<(string Name, byte[] Data)?> PickImageFileAsync() =>
                _exception is not null
                    ? Task.FromException<(string Name, byte[] Data)?>(_exception)
                    : Task.FromResult(_image);

            public byte[]? SavedImage { get; private set; }

            public string? SavedImageName { get; private set; }

            public string? SavedImageExtension { get; private set; }

            public Exception? SaveException { get; set; }

            public Task<bool> SaveImageFileAsync(byte[] imageData, string suggestedName, string extension)
            {
                var exception = SaveException ?? _exception;
                if (exception is not null)
                {
                    return Task.FromException<bool>(exception);
                }
                SavedImage = imageData;
                SavedImageName = suggestedName;
                SavedImageExtension = extension;
                return Task.FromResult(true);
            }

            public Task<bool> SaveTextFileAsync(string text) =>
                _exception is not null ? Task.FromException<bool>(_exception) : Task.FromResult(true);

            public Task<bool> SavePngFileAsync(byte[] pngData) =>
                _exception is not null ? Task.FromException<bool>(_exception) : Task.FromResult(true);
        }
    }
}

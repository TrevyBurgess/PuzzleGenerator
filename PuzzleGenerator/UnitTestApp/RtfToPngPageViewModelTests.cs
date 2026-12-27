using PuzzleGenerator.Services;
using PuzzleGenerator.ViewModels;

namespace UnitTestApp
{
    [TestClass]
    public class RtfToPngPageViewModelTests
    {
        private const string RtfContent = @"{\rtf1\ansi Hello}";

        [TestMethod]
        public void Title_ReturnsRtfToPng()
        {
            var viewModel = new RtfToPngPageViewModel();

            Assert.AreEqual("RTF to PNG", viewModel.Title);
        }

        [TestMethod]
        public async Task LoadRtfCommand_FilePicked_SetsNameAndText()
        {
            var viewModel = new RtfToPngPageViewModel(new StubFilePicker(("doc.rtf", RtfContent)));

            await viewModel.LoadRtfCommand.ExecuteAsync(null);

            Assert.AreEqual("doc.rtf", viewModel.FileName);
            Assert.AreEqual(RtfContent, viewModel.RtfText);
            Assert.IsTrue(string.IsNullOrEmpty(viewModel.ErrorMessage));
        }

        [TestMethod]
        public async Task LoadRtfCommand_Cancelled_KeepsState()
        {
            var viewModel = new RtfToPngPageViewModel(new StubFilePicker(((string Name, string Text)?)null))
            {
                FileName = "old.rtf",
                RtfText = "old content",
            };

            await viewModel.LoadRtfCommand.ExecuteAsync(null);

            Assert.AreEqual("old.rtf", viewModel.FileName);
            Assert.AreEqual("old content", viewModel.RtfText);
        }

        [TestMethod]
        public async Task LoadRtfCommand_PickerThrows_SetsErrorMessage()
        {
            var viewModel = new RtfToPngPageViewModel(new StubFilePicker(new IOException("disk gone")));

            await viewModel.LoadRtfCommand.ExecuteAsync(null);

            Assert.IsFalse(string.IsNullOrWhiteSpace(viewModel.ErrorMessage));
        }

        [TestMethod]
        public void GeneratePngCommand_BeforeLoad_IsDisabled()
        {
            var viewModel = new RtfToPngPageViewModel(new StubFilePicker(((string Name, string Text)?)null));

            Assert.IsFalse(viewModel.GeneratePngCommand.CanExecute(null));
        }

        [TestMethod]
        public async Task GeneratePngCommand_AfterLoad_SavesPngBytes()
        {
            var picker = new StubFilePicker(("doc.rtf", RtfContent));
            var viewModel = new RtfToPngPageViewModel(picker);

            await viewModel.LoadRtfCommand.ExecuteAsync(null);
            Assert.IsTrue(viewModel.GeneratePngCommand.CanExecute(null));
            await viewModel.GeneratePngCommand.ExecuteAsync(null);

            Assert.IsNotNull(picker.SavedPng);
            Assert.IsGreaterThan(8, picker.SavedPng.Length);
            Assert.AreEqual(0x89, picker.SavedPng[0]);
            Assert.AreEqual((byte)'P', picker.SavedPng[1]);
            Assert.IsTrue(string.IsNullOrEmpty(viewModel.ErrorMessage));
        }

        [TestMethod]
        public async Task GeneratePngCommand_SaveThrows_SetsErrorMessage()
        {
            var picker = new StubFilePicker(("doc.rtf", RtfContent)) { SaveException = new IOException("disk gone") };
            var viewModel = new RtfToPngPageViewModel(picker);

            await viewModel.LoadRtfCommand.ExecuteAsync(null);
            await viewModel.GeneratePngCommand.ExecuteAsync(null);

            Assert.IsFalse(string.IsNullOrWhiteSpace(viewModel.ErrorMessage));
        }

        [TestMethod]
        public void FileNameVisibility_CollapsedUntilFileLoaded()
        {
            var viewModel = new RtfToPngPageViewModel();

            Assert.AreEqual(Microsoft.UI.Xaml.Visibility.Collapsed, viewModel.FileNameVisibility);

            viewModel.FileName = "doc.rtf";

            Assert.AreEqual(Microsoft.UI.Xaml.Visibility.Visible, viewModel.FileNameVisibility);
        }

        private sealed class StubFilePicker : IFilePicker
        {
            private readonly (string Name, string Text)? _rtf;
            private readonly Exception? _exception;

            public StubFilePicker((string Name, string Text)? rtf) => _rtf = rtf;

            public StubFilePicker(Exception exception) => _exception = exception;

            public byte[]? SavedPng { get; private set; }

            public Exception? SaveException { get; set; }

            public Task<string?> PickTextFileAsync() =>
                _exception is not null ? Task.FromException<string?>(_exception) : Task.FromResult<string?>(null);

            public Task<(string Name, string Text)?> PickRtfFileAsync() =>
                _exception is not null
                    ? Task.FromException<(string Name, string Text)?>(_exception)
                    : Task.FromResult(_rtf);

            public Task<(string Name, byte[] Data)?> PickImageFileAsync() =>
                _exception is not null
                    ? Task.FromException<(string Name, byte[] Data)?>(_exception)
                    : Task.FromResult<(string Name, byte[] Data)?>(null);

            public Task<bool> SaveImageFileAsync(byte[] imageData, string suggestedName, string extension) =>
                _exception is not null ? Task.FromException<bool>(_exception) : Task.FromResult(true);

            public Task<bool> SaveTextFileAsync(string text) =>
                _exception is not null ? Task.FromException<bool>(_exception) : Task.FromResult(true);

            public Task<bool> SavePngFileAsync(byte[] pngData)
            {
                var exception = SaveException ?? _exception;
                if (exception is not null)
                {
                    return Task.FromException<bool>(exception);
                }
                SavedPng = pngData;
                return Task.FromResult(true);
            }
        }
    }
}

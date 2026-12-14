using PuzzleGenerator.Services;
using PuzzleGenerator.ViewModels;

namespace UnitTestApp
{
    [TestClass]
    public class SodukoPageViewModelTests
    {
        [TestMethod]
        public void Title_ReturnsSoduko()
        {
            var viewModel = new SodukoPageViewModel();

            Assert.AreEqual("Soduko", viewModel.Title);
        }

        [TestMethod]
        public void GenerateCommand_ProducesBoxedNineByNineGrid()
        {
            var viewModel = new SodukoPageViewModel();

            viewModel.GenerateCommand.Execute(null);

            Assert.IsTrue(string.IsNullOrEmpty(viewModel.ErrorMessage));
            var lines = viewModel.PuzzleText.Split('\n');
            var gridLines = lines.Where(l => l.StartsWith('║')).ToList();
            Assert.AreEqual(9, gridLines.Count);
            Assert.IsTrue(lines[0].StartsWith('╔'));
            Assert.IsTrue(lines[^1].StartsWith('╚'));
        }

        [TestMethod]
        public void SavePngCommand_BeforeGenerate_IsDisabled()
        {
            var viewModel = new SodukoPageViewModel(new StubFilePicker());

            Assert.IsFalse(viewModel.SavePngCommand.CanExecute(null));
        }

        [TestMethod]
        public async Task SavePngCommand_AfterGenerate_SavesPngBytes()
        {
            var picker = new StubFilePicker();
            var viewModel = new SodukoPageViewModel(picker);

            viewModel.GenerateCommand.Execute(null);
            Assert.IsTrue(viewModel.SavePngCommand.CanExecute(null));
            await viewModel.SavePngCommand.ExecuteAsync(null);

            Assert.IsNotNull(picker.SavedPng);
            Assert.IsGreaterThan(8, picker.SavedPng.Length);
            Assert.AreEqual(0x89, picker.SavedPng[0]);
            Assert.AreEqual((byte)'P', picker.SavedPng[1]);
            Assert.IsTrue(string.IsNullOrEmpty(viewModel.ErrorMessage));
        }

        [TestMethod]
        public async Task SavePngCommand_PickerThrows_SetsErrorMessage()
        {
            var picker = new StubFilePicker(new IOException("disk gone"));
            var viewModel = new SodukoPageViewModel(picker);

            viewModel.GenerateCommand.Execute(null);
            await viewModel.SavePngCommand.ExecuteAsync(null);

            Assert.IsFalse(string.IsNullOrWhiteSpace(viewModel.ErrorMessage));
        }

        private sealed class StubFilePicker : IFilePicker
        {
            private readonly Exception? _exception;

            public StubFilePicker(Exception? exception = null) => _exception = exception;

            public byte[]? SavedPng { get; private set; }

            public Task<string?> PickTextFileAsync() =>
                _exception is not null ? Task.FromException<string?>(_exception) : Task.FromResult<string?>(null);

            public Task<bool> SaveTextFileAsync(string text) =>
                _exception is not null ? Task.FromException<bool>(_exception) : Task.FromResult(true);

            public Task<bool> SavePngFileAsync(byte[] pngData)
            {
                if (_exception is not null)
                {
                    return Task.FromException<bool>(_exception);
                }
                SavedPng = pngData;
                return Task.FromResult(true);
            }
        }
    }
}

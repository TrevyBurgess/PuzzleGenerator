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
        public void Difficulties_AreEasyMediumHard()
        {
            var viewModel = new SodukoPageViewModel();

            CollectionAssert.AreEqual(
                new List<string> { "Easy", "Medium", "Hard" }, viewModel.Difficulties.ToList());
            Assert.AreEqual(1, viewModel.DifficultyIndex);
        }

        [TestMethod]
        public void Constructor_SavedDifficulty_RestoresIndex()
        {
            var settings = new Dictionary<string, object> { ["SodukoDifficulty"] = 2 };

            var viewModel = new SodukoPageViewModel(settings: settings);

            Assert.AreEqual(2, viewModel.DifficultyIndex);
        }

        [TestMethod]
        public void Constructor_OutOfRangeDifficulty_ClampsToList()
        {
            var settings = new Dictionary<string, object> { ["SodukoDifficulty"] = 99 };

            var viewModel = new SodukoPageViewModel(settings: settings);

            Assert.AreEqual(viewModel.Difficulties.Count - 1, viewModel.DifficultyIndex);
        }

        [TestMethod]
        public void DifficultyIndex_Change_WritesToSettings()
        {
            var settings = new Dictionary<string, object>();
            var viewModel = new SodukoPageViewModel(settings: settings);

            viewModel.DifficultyIndex = 0;

            Assert.AreEqual(0, settings["SodukoDifficulty"]);
        }

        [TestMethod]
        public void GenerateCommand_EachDifficulty_Generates()
        {
            for (int i = 0; i < 3; i++)
            {
                var viewModel = new SodukoPageViewModel { DifficultyIndex = i };

                viewModel.GenerateCommand.Execute(null);

                Assert.IsTrue(string.IsNullOrEmpty(viewModel.ErrorMessage));
                Assert.IsTrue(viewModel.PuzzleText.Contains('║'));
            }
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

            public Task<(string Name, string Text)?> PickRtfFileAsync() =>
                _exception is not null
                    ? Task.FromException<(string Name, string Text)?>(_exception)
                    : Task.FromResult<(string Name, string Text)?>(null);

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

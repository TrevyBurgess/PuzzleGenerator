using PuzzleGenerator.Services;
using PuzzleGenerator.ViewModels;

namespace UnitTestApp
{
    [TestClass]
    public class WordSearchPageViewModelTests
    {
        [TestMethod]
        public void Title_ReturnsWordSearch()
        {
            var viewModel = new WordSearchPageViewModel();

            Assert.AreEqual("Word Search", viewModel.Title);
        }

        [TestMethod]
        public void GenerateCommand_DefaultInput_ProducesGridWithRowCount()
        {
            var viewModel = new WordSearchPageViewModel();

            viewModel.GenerateCommand.Execute(null);

            Assert.IsTrue(string.IsNullOrEmpty(viewModel.ErrorMessage));
            Assert.AreEqual((int)viewModel.Rows, viewModel.PuzzleText.Split('\n').Length);
        }

        [TestMethod]
        public void GenerateCommand_EmptyWords_SetsErrorMessage()
        {
            var viewModel = new WordSearchPageViewModel
            {
                WordsText = string.Empty
            };

            viewModel.GenerateCommand.Execute(null);

            Assert.IsFalse(string.IsNullOrWhiteSpace(viewModel.ErrorMessage));
            Assert.AreEqual(string.Empty, viewModel.PuzzleText);
        }

        [TestMethod]
        public void GenerateCommand_WordTooLong_SetsErrorMessage()
        {
            var viewModel = new WordSearchPageViewModel
            {
                WordsText = "SUPERCALIFRAGILISTIC"
            };

            viewModel.GenerateCommand.Execute(null);

            Assert.IsFalse(string.IsNullOrWhiteSpace(viewModel.ErrorMessage));
        }

        [TestMethod]
        public void GenerateCommand_WordLeftOut_GeneratesWithoutError()
        {
            var viewModel = new WordSearchPageViewModel
            {
                WordsText = "CAT\nSUPERCALIFRAGILISTIC"
            };

            viewModel.GenerateCommand.Execute(null);

            Assert.IsTrue(viewModel.HasPuzzle);
            Assert.IsTrue(viewModel.WordListColumns.SelectMany(c => c).SequenceEqual(new[] { "CAT" }));
            Assert.IsTrue(string.IsNullOrEmpty(viewModel.ErrorMessage));
        }

        [TestMethod]
        public async Task LoadWordsCommand_FilePicked_ReplacesWordsText()
        {
            var viewModel = new WordSearchPageViewModel(new StubFilePicker("APPLE\nBANANA"));

            await viewModel.LoadWordsCommand.ExecuteAsync(null);

            Assert.AreEqual("APPLE\nBANANA", viewModel.WordsText);
        }

        [TestMethod]
        public async Task LoadWordsCommand_Cancelled_KeepsWordsText()
        {
            var viewModel = new WordSearchPageViewModel(new StubFilePicker((string?)null))
            {
                WordsText = "CHERRY"
            };

            await viewModel.LoadWordsCommand.ExecuteAsync(null);

            Assert.AreEqual("CHERRY", viewModel.WordsText);
        }

        [TestMethod]
        public async Task LoadWordsCommand_PickerThrows_SetsErrorMessage()
        {
            var viewModel = new WordSearchPageViewModel(new StubFilePicker(new IOException("disk gone")));

            await viewModel.LoadWordsCommand.ExecuteAsync(null);

            Assert.IsFalse(string.IsNullOrWhiteSpace(viewModel.ErrorMessage));
        }

        [TestMethod]
        public void GenerateCommand_Success_SetsSortedWordList()
        {
            var viewModel = new WordSearchPageViewModel
            {
                WordsText = "ZEBRA\nAPPLE\nMANGO"
            };

            viewModel.GenerateCommand.Execute(null);

            Assert.IsTrue(viewModel.WordListColumns
                .SelectMany(c => c)
                .SequenceEqual(new[] { "APPLE", "MANGO", "ZEBRA" }));
        }

        [TestMethod]
        public void GenerateCommand_MoreWordsThanFitColumn_SplitsIntoColumns()
        {
            // WordsPerColumn is 12; 25 words -> columns of 12, 12, and 1.
            var viewModel = new WordSearchPageViewModel
            {
                WordsText = string.Join('\n', Enumerable.Range(0, 25).Select(i => ((char)('A' + i)).ToString())),
                Rows = 30,
                Columns = 30
            };

            viewModel.GenerateCommand.Execute(null);

            Assert.AreEqual(3, viewModel.WordListColumns.Count);
            Assert.IsTrue(viewModel.WordListColumns[0].SequenceEqual(
                new[] { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L" }));
            Assert.IsTrue(viewModel.WordListColumns[1].SequenceEqual(
                new[] { "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X" }));
            Assert.IsTrue(viewModel.WordListColumns[2].SequenceEqual(new[] { "Y" }));
        }

        [TestMethod]
        public void Constructor_SavedDimensions_RestoresRowsAndColumns()
        {
            var settings = new Dictionary<string, object>
            {
                ["WordSearchRows"] = 15,
                ["WordSearchColumns"] = 9,
            };

            var viewModel = new WordSearchPageViewModel(settings: settings);

            Assert.AreEqual(15, viewModel.Rows);
            Assert.AreEqual(9, viewModel.Columns);
        }

        [TestMethod]
        public void Constructor_OutOfRangeDimensions_ClampsToSliderBounds()
        {
            var settings = new Dictionary<string, object>
            {
                ["WordSearchRows"] = 999,
                ["WordSearchColumns"] = 0,
            };

            var viewModel = new WordSearchPageViewModel(settings: settings);

            Assert.AreEqual(viewModel.MaximumGridSize, viewModel.Rows);
            Assert.AreEqual(viewModel.MinimumGridSize, viewModel.Columns);
        }

        [TestMethod]
        public void RowsAndColumns_Change_WritesToSettings()
        {
            var settings = new Dictionary<string, object>();
            _ = new WordSearchPageViewModel(settings: settings)
            {
                Rows = 18,
                Columns = 22
            };

            Assert.AreEqual(18, settings["WordSearchRows"]);
            Assert.AreEqual(22, settings["WordSearchColumns"]);
        }

        [TestMethod]
        public async Task SaveWordsCommand_FilePicked_SavesWordsText()
        {
            var picker = new StubFilePicker((string?)null);
            var viewModel = new WordSearchPageViewModel(picker)
            {
                WordsText = "APPLE\nBANANA"
            };

            await viewModel.SaveWordsCommand.ExecuteAsync(null);

            Assert.AreEqual("APPLE\nBANANA", picker.SavedText);
            Assert.IsTrue(string.IsNullOrEmpty(viewModel.ErrorMessage));
        }

        [TestMethod]
        public async Task SaveWordsCommand_Cancelled_NoErrorMessage()
        {
            var picker = new StubFilePicker((string?)null) { SaveResult = false };
            var viewModel = new WordSearchPageViewModel(picker);

            await viewModel.SaveWordsCommand.ExecuteAsync(null);

            Assert.IsTrue(string.IsNullOrEmpty(viewModel.ErrorMessage));
        }

        [TestMethod]
        public async Task SaveWordsCommand_PickerThrows_SetsErrorMessage()
        {
            var viewModel = new WordSearchPageViewModel(new StubFilePicker(new IOException("disk gone")));

            await viewModel.SaveWordsCommand.ExecuteAsync(null);

            Assert.IsFalse(string.IsNullOrWhiteSpace(viewModel.ErrorMessage));
        }

        [TestMethod]
        public void SavePngCommand_BeforeGenerate_IsDisabled()
        {
            var viewModel = new WordSearchPageViewModel(new StubFilePicker((string?)null));

            Assert.IsFalse(viewModel.SavePngCommand.CanExecute(null));
        }

        [TestMethod]
        public async Task SavePngCommand_AfterGenerate_SavesPngBytes()
        {
            var picker = new StubFilePicker((string?)null);
            var viewModel = new WordSearchPageViewModel(picker);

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
            var viewModel = new WordSearchPageViewModel(picker);

            viewModel.GenerateCommand.Execute(null);
            await viewModel.SavePngCommand.ExecuteAsync(null);

            Assert.IsFalse(string.IsNullOrWhiteSpace(viewModel.ErrorMessage));
        }

        [TestMethod]
        public void IncludeWords_DefaultsToUnchecked()
        {
            Assert.IsFalse(new WordSearchPageViewModel().IncludeWords);
        }

        [TestMethod]
        public void Constructor_SavedIncludeWords_RestoresFlag()
        {
            var settings = new Dictionary<string, object>
            {
                ["WordSearchIncludeWords"] = true,
            };

            var viewModel = new WordSearchPageViewModel(settings: settings);

            Assert.IsTrue(viewModel.IncludeWords);
        }

        [TestMethod]
        public void IncludeWords_Change_WritesToSettings()
        {
            var settings = new Dictionary<string, object>();
            _ = new WordSearchPageViewModel(settings: settings)
            {
                IncludeWords = true
            };

            Assert.AreEqual(true, settings["WordSearchIncludeWords"]);
        }

        [TestMethod]
        public async Task SavePngCommand_IncludeWordsUnchecked_SavesGridOnly()
        {
            var picker = new StubFilePicker((string?)null);
            var viewModel = new WordSearchPageViewModel(picker);
            viewModel.GenerateCommand.Execute(null);

            await viewModel.SavePngCommand.ExecuteAsync(null);
            int gridOnlyHeight = PngHeight(picker.SavedPng!);

            viewModel.IncludeWords = true;
            await viewModel.SavePngCommand.ExecuteAsync(null);
            int withWordsHeight = PngHeight(picker.SavedPng!);

            Assert.IsTrue(gridOnlyHeight < withWordsHeight,
                $"grid-only {gridOnlyHeight} should be shorter than with-words {withWordsHeight}");
        }

        private static int PngHeight(byte[] png) =>
            (png[20] << 24) | (png[21] << 16) | (png[22] << 8) | png[23];

        private sealed class StubFilePicker : IFilePicker
        {
            private readonly string? _text;
            private readonly Exception? _exception;

            public StubFilePicker(string? text) => _text = text;

            public StubFilePicker(Exception exception) => _exception = exception;

            public string? SavedText { get; private set; }

            public byte[]? SavedPng { get; private set; }

            public bool SaveResult { get; set; } = true;

            public Task<string?> PickTextFileAsync() =>
                _exception is not null ? Task.FromException<string?>(_exception) : Task.FromResult(_text);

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

            public Task<bool> SaveTextFileAsync(string text)
            {
                if (_exception is not null)
                {
                    return Task.FromException<bool>(_exception);
                }
                SavedText = text;
                return Task.FromResult(SaveResult);
            }

            public Task<bool> SavePngFileAsync(byte[] pngData)
            {
                if (_exception is not null)
                {
                    return Task.FromException<bool>(_exception);
                }
                SavedPng = pngData;
                return Task.FromResult(SaveResult);
            }
        }
    }
}

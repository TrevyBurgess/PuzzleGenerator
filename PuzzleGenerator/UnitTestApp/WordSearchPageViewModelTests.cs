using Microsoft.VisualStudio.TestTools.UnitTesting;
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
        public async Task LoadWordsCommand_FilePicked_ReplacesWordsText()
        {
            var viewModel = new WordSearchPageViewModel(new StubTextFilePicker("APPLE\nBANANA"));

            await viewModel.LoadWordsCommand.ExecuteAsync(null);

            Assert.AreEqual("APPLE\nBANANA", viewModel.WordsText);
        }

        [TestMethod]
        public async Task LoadWordsCommand_Cancelled_KeepsWordsText()
        {
            var viewModel = new WordSearchPageViewModel(new StubTextFilePicker((string?)null))
            {
                WordsText = "CHERRY"
            };

            await viewModel.LoadWordsCommand.ExecuteAsync(null);

            Assert.AreEqual("CHERRY", viewModel.WordsText);
        }

        [TestMethod]
        public async Task LoadWordsCommand_PickerThrows_SetsErrorMessage()
        {
            var viewModel = new WordSearchPageViewModel(new StubTextFilePicker(new IOException("disk gone")));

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

            Assert.AreEqual("APPLE, MANGO, ZEBRA", viewModel.WordListText);
        }

        [TestMethod]
        public async Task SaveWordsCommand_FilePicked_SavesWordsText()
        {
            var picker = new StubTextFilePicker((string?)null);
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
            var picker = new StubTextFilePicker((string?)null) { SaveResult = false };
            var viewModel = new WordSearchPageViewModel(picker);

            await viewModel.SaveWordsCommand.ExecuteAsync(null);

            Assert.IsTrue(string.IsNullOrEmpty(viewModel.ErrorMessage));
        }

        [TestMethod]
        public async Task SaveWordsCommand_PickerThrows_SetsErrorMessage()
        {
            var viewModel = new WordSearchPageViewModel(new StubTextFilePicker(new IOException("disk gone")));

            await viewModel.SaveWordsCommand.ExecuteAsync(null);

            Assert.IsFalse(string.IsNullOrWhiteSpace(viewModel.ErrorMessage));
        }

        private sealed class StubTextFilePicker : ITextFilePicker
        {
            private readonly string? _text;
            private readonly Exception? _exception;

            public StubTextFilePicker(string? text) => _text = text;

            public StubTextFilePicker(Exception exception) => _exception = exception;

            public string? SavedText { get; private set; }

            public bool SaveResult { get; set; } = true;

            public Task<string?> PickTextFileAsync() =>
                _exception is not null ? Task.FromException<string?>(_exception) : Task.FromResult(_text);

            public Task<bool> SaveTextFileAsync(string text)
            {
                if (_exception is not null)
                {
                    return Task.FromException<bool>(_exception);
                }
                SavedText = text;
                return Task.FromResult(SaveResult);
            }
        }
    }
}

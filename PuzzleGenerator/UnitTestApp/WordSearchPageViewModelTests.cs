using Microsoft.VisualStudio.TestTools.UnitTesting;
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
    }
}

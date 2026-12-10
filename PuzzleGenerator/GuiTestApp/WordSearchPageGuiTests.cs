using GuiTestApp.Utilities;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PuzzleGenerator.Views;

namespace GuiTestApp
{
    [TestClass]
    public class WordSearchPageGuiTests
    {
        [GuiTestMethod]
        public async Task Controls_ArePresent()
        {
            var page = await GuiTest.LoadPageAsync<WordSearchPage>();

            Assert.IsNotNull(VisualTreeSearch.FindDescendant<TextBox>(page, "WordsTextBox"));
            Assert.IsNotNull(VisualTreeSearch.FindDescendant<Slider>(page, "RowsSlider"));
            Assert.IsNotNull(VisualTreeSearch.FindDescendant<Slider>(page, "ColumnsSlider"));
            Assert.IsNotNull(VisualTreeSearch.FindDescendant<Button>(page, "GenerateButton"));
        }

        [GuiTestMethod]
        public async Task GenerateButton_Click_ShowsPuzzleGrid()
        {
            var page = await GuiTest.LoadPageAsync<WordSearchPage>();
            var generateButton = GuiTest.Find<Button>(page, "GenerateButton");

            new ButtonAutomationPeer(generateButton).Invoke();
            await GuiTest.FlushAsync();

            var puzzleText = GuiTest.Find<TextBlock>(page, "PuzzleText");
            Assert.IsFalse(string.IsNullOrWhiteSpace(puzzleText.Text));
        }

        [GuiTestMethod]
        public async Task GenerateButton_EmptyWords_ShowsErrorMessage()
        {
            var page = await GuiTest.LoadPageAsync<WordSearchPage>();
            var wordsBox = GuiTest.Find<TextBox>(page, "WordsTextBox");
            var generateButton = GuiTest.Find<Button>(page, "GenerateButton");
            wordsBox.Text = string.Empty;

            new ButtonAutomationPeer(generateButton).Invoke();
            await GuiTest.FlushAsync();

            var errorText = GuiTest.Find<TextBlock>(page, "ErrorText");
            Assert.IsFalse(string.IsNullOrWhiteSpace(errorText.Text));
        }

        [GuiTestMethod]
        public async Task RowsSlider_Change_UpdatesViewModel()
        {
            var page = await GuiTest.LoadPageAsync<WordSearchPage>();
            var slider = GuiTest.Find<Slider>(page, "RowsSlider");

            slider.Value = 7;
            await GuiTest.FlushAsync();

            Assert.AreEqual(7, page.ViewModel.Rows);
        }
    }
}

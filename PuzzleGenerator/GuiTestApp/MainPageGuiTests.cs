using GuiTestApp.Utilities;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PuzzleGenerator;
using PuzzleGenerator.Views;

namespace GuiTestApp
{
    [TestClass]
    public class MainPageGuiTests
    {
        [GuiTestMethod]
        public async Task Loaded_NavigatesToHomePage()
        {
            var page = await GuiTest.LoadPageAsync<MainPage>();

            var frame = GuiTest.Find<Frame>(page, "ContentFrame");
            Assert.IsInstanceOfType<HomePage>(frame.Content);
        }

        [GuiTestMethod]
        public async Task NavButtons_ArePresent()
        {
            var page = await GuiTest.LoadPageAsync<MainPage>();

            Assert.IsNotNull(VisualTreeSearch.FindDescendant<Button>(page, "NavHomeButton"));
            Assert.IsNotNull(VisualTreeSearch.FindDescendant<Button>(page, "NavWordSearchButton"));
            Assert.IsNotNull(VisualTreeSearch.FindDescendant<Button>(page, "NavSodukoButton"));
            Assert.IsNotNull(VisualTreeSearch.FindDescendant<Button>(page, "NavRtfToPngButton"));
            Assert.IsNotNull(VisualTreeSearch.FindDescendant<Button>(page, "NavImageEditorButton"));
            Assert.IsNotNull(VisualTreeSearch.FindDescendant<Button>(page, "NavSettingsButton"));
            Assert.IsNotNull(VisualTreeSearch.FindDescendant<SplitView>(page, "RootSplitView"));
        }

        [GuiTestMethod]
        public async Task NavWordSearchButton_Click_NavigatesToWordSearchPage()
        {
            var page = await GuiTest.LoadPageAsync<MainPage>();
            var button = GuiTest.Find<Button>(page, "NavWordSearchButton");

            new ButtonAutomationPeer(button).Invoke();
            await GuiTest.FlushAsync();
            await GuiTest.FlushAsync();

            var frame = GuiTest.Find<Frame>(page, "ContentFrame");
            Assert.IsInstanceOfType<WordSearchPage>(frame.Content);
        }

        [GuiTestMethod]
        public async Task NavSodukoButton_Click_NavigatesToSodukoPage()
        {
            var page = await GuiTest.LoadPageAsync<MainPage>();
            var button = GuiTest.Find<Button>(page, "NavSodukoButton");

            new ButtonAutomationPeer(button).Invoke();
            await GuiTest.FlushAsync();
            await GuiTest.FlushAsync();

            var frame = GuiTest.Find<Frame>(page, "ContentFrame");
            Assert.IsInstanceOfType<SodukoPage>(frame.Content);
        }

        [GuiTestMethod]
        public async Task TogglePaneButton_Click_OpensPane()
        {
            var page = await GuiTest.LoadPageAsync<MainPage>();
            var splitView = GuiTest.Find<SplitView>(page, "RootSplitView");
            var button = GuiTest.Find<Button>(page, "TogglePaneButton");
            Assert.IsFalse(splitView.IsPaneOpen);

            new ButtonAutomationPeer(button).Invoke();
            await GuiTest.FlushAsync();

            Assert.IsTrue(splitView.IsPaneOpen);
        }
    }
}

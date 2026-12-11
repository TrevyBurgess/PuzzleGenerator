using Microsoft.VisualStudio.TestTools.UnitTesting;
using PuzzleGenerator.ViewModels;

namespace UnitTestApp
{
    [TestClass]
    public class MainPageViewModelTests
    {
        [TestMethod]
        public void ResizePane_PositiveDelta_IncreasesWidth()
        {
            var viewModel = new MainPageViewModel();
            double initial = viewModel.OpenPaneLength;

            viewModel.ResizePane(50);

            Assert.AreEqual(initial + 50, viewModel.OpenPaneLength);
        }

        [TestMethod]
        public void ResizePane_NegativeDelta_DecreasesWidth()
        {
            var viewModel = new MainPageViewModel();
            double initial = viewModel.OpenPaneLength;

            viewModel.ResizePane(-30);

            Assert.AreEqual(initial - 30, viewModel.OpenPaneLength);
        }

        [TestMethod]
        public void ResizePane_LargePositiveDelta_ClampsAtMaximum()
        {
            var viewModel = new MainPageViewModel();

            viewModel.ResizePane(10000);

            Assert.AreEqual(MainPageViewModel.MaxPaneWidth, viewModel.OpenPaneLength);
        }

        [TestMethod]
        public void ResizePane_LargeNegativeDelta_ClampsAtMinimum()
        {
            var viewModel = new MainPageViewModel();

            viewModel.ResizePane(-10000);

            Assert.AreEqual(MainPageViewModel.MinPaneWidth, viewModel.OpenPaneLength);
        }

        [TestMethod]
        public void TogglePaneCommand_TogglesIsPaneOpen()
        {
            var viewModel = new MainPageViewModel();
            Assert.IsFalse(viewModel.IsPaneOpen);

            viewModel.TogglePaneCommand.Execute(null);
            Assert.IsTrue(viewModel.IsPaneOpen);

            viewModel.TogglePaneCommand.Execute(null);
            Assert.IsFalse(viewModel.IsPaneOpen);
        }

        [TestMethod]
        public void ResizePane_ZeroDelta_WidthUnchanged()
        {
            var viewModel = new MainPageViewModel();
            double initial = viewModel.OpenPaneLength;

            viewModel.ResizePane(0);

            Assert.AreEqual(initial, viewModel.OpenPaneLength);
        }

        [TestMethod]
        public void Constructor_SavedPaneState_RestoresOpenAndWidth()
        {
            var settings = new Dictionary<string, object>
            {
                ["SplitViewIsPaneOpen"] = true,
                ["SplitViewOpenPaneLength"] = 300.0,
            };

            var viewModel = new MainPageViewModel(settings);

            Assert.IsTrue(viewModel.IsPaneOpen);
            Assert.AreEqual(300.0, viewModel.OpenPaneLength);
        }

        [TestMethod]
        public void Constructor_OutOfRangeWidth_ClampsToPaneBounds()
        {
            var settings = new Dictionary<string, object>
            {
                ["SplitViewIsPaneOpen"] = true,
                ["SplitViewOpenPaneLength"] = 9999.0,
            };

            var viewModel = new MainPageViewModel(settings);

            Assert.AreEqual(MainPageViewModel.MaxPaneWidth, viewModel.OpenPaneLength);
        }

        [TestMethod]
        public void IsPaneOpen_Change_WritesToSettings()
        {
            var settings = new Dictionary<string, object>();
            var viewModel = new MainPageViewModel(settings);

            viewModel.IsPaneOpen = true;

            Assert.AreEqual(true, settings["SplitViewIsPaneOpen"]);
        }

        [TestMethod]
        public void ResizePane_Change_WritesWidthToSettings()
        {
            var settings = new Dictionary<string, object>();
            var viewModel = new MainPageViewModel(settings);

            viewModel.ResizePane(50);

            Assert.AreEqual(250.0, settings["SplitViewOpenPaneLength"]);
        }
    }
}

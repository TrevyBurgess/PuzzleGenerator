using Microsoft.VisualStudio.TestTools.UnitTesting;
using PuzzleGenerator.ViewModels;

namespace UnitTestApp
{
    [TestClass]
    public class SettingsPageViewModelTests
    {
        [TestMethod]
        public void Title_ReturnsSettings()
        {
            var viewModel = new SettingsPageViewModel();

            Assert.AreEqual("Settings", viewModel.Title);
        }

        [TestMethod]
        public void Title_Default_IsNotNullOrEmpty()
        {
            var viewModel = new SettingsPageViewModel();

            Assert.IsFalse(string.IsNullOrWhiteSpace(viewModel.Title));
        }

        [TestMethod]
        public void Title_IsDeterministic()
        {
            var first = new SettingsPageViewModel();
            var second = new SettingsPageViewModel();

            Assert.AreEqual(first.Title, second.Title);
        }
    }
}

using Microsoft.VisualStudio.TestTools.UnitTesting;
using PuzzleGenerator.ViewModels;

namespace UnitTestApp
{
    [TestClass]
    public class HomePageViewModelTests
    {
        [TestMethod]
        public void Title_ReturnsHome()
        {
            var viewModel = new HomePageViewModel();

            Assert.AreEqual("Home", viewModel.Title);
        }

        [TestMethod]
        public void Greeting_Default_IsNotNullOrEmpty()
        {
            var viewModel = new HomePageViewModel();

            Assert.IsFalse(string.IsNullOrWhiteSpace(viewModel.Greeting));
        }

        [TestMethod]
        public void Greeting_IsDeterministic()
        {
            var first = new HomePageViewModel();
            var second = new HomePageViewModel();

            Assert.AreEqual(first.Greeting, second.Greeting);
        }
    }
}

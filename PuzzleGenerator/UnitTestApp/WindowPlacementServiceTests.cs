using Microsoft.VisualStudio.TestTools.UnitTesting;
using PuzzleGenerator.Services;

namespace UnitTestApp
{
    [TestClass]
    public class WindowPlacementServiceTests
    {
        [TestMethod]
        public void Write_StoresAllBounds()
        {
            var settings = new Dictionary<string, object>();

            WindowPlacementService.Write(settings, 10, 20, 800, 600);

            Assert.AreEqual(10, settings["WindowPositionX"]);
            Assert.AreEqual(20, settings["WindowPositionY"]);
            Assert.AreEqual(800, settings["WindowWidth"]);
            Assert.AreEqual(600, settings["WindowHeight"]);
        }

        [TestMethod]
        public void TryRead_RoundTripsBounds()
        {
            var settings = new Dictionary<string, object>();
            WindowPlacementService.Write(settings, -100, 300, 1024, 768);

            Assert.IsTrue(WindowPlacementService.TryRead(
                settings, out int x, out int y, out int width, out int height));
            Assert.AreEqual(-100, x);
            Assert.AreEqual(300, y);
            Assert.AreEqual(1024, width);
            Assert.AreEqual(768, height);
        }

        [TestMethod]
        public void TryRead_EmptySettings_ReturnsFalse()
        {
            Assert.IsFalse(WindowPlacementService.TryRead(
                new Dictionary<string, object>(), out _, out _, out _, out _));
        }

        [TestMethod]
        public void TryRead_MissingHeight_ReturnsFalse()
        {
            var settings = new Dictionary<string, object>
            {
                ["WindowPositionX"] = 10,
                ["WindowPositionY"] = 20,
                ["WindowWidth"] = 800,
            };

            Assert.IsFalse(WindowPlacementService.TryRead(settings, out _, out _, out _, out _));
        }

        [TestMethod]
        public void TryRead_WrongValueType_ReturnsFalse()
        {
            var settings = new Dictionary<string, object>
            {
                ["WindowPositionX"] = "ten",
                ["WindowPositionY"] = 20,
                ["WindowWidth"] = 800,
                ["WindowHeight"] = 600,
            };

            Assert.IsFalse(WindowPlacementService.TryRead(settings, out _, out _, out _, out _));
        }
    }
}

using Microsoft.VisualStudio.TestTools.UnitTesting;
using PuzzleGenerator.Services;

namespace UnitTestApp
{
    [TestClass]
    public class SplitViewSettingsServiceTests
    {
        [TestMethod]
        public void Write_StoresPaneState()
        {
            var settings = new Dictionary<string, object>();

            SplitViewSettingsService.Write(settings, true, 320.5);

            Assert.AreEqual(true, settings["SplitViewIsPaneOpen"]);
            Assert.AreEqual(320.5, settings["SplitViewOpenPaneLength"]);
        }

        [TestMethod]
        public void TryRead_RoundTripsPaneState()
        {
            var settings = new Dictionary<string, object>();
            SplitViewSettingsService.Write(settings, true, 250.0);

            Assert.IsTrue(SplitViewSettingsService.TryRead(
                settings, out bool isPaneOpen, out double openPaneLength));
            Assert.IsTrue(isPaneOpen);
            Assert.AreEqual(250.0, openPaneLength);
        }

        [TestMethod]
        public void TryRead_EmptySettings_ReturnsFalse()
        {
            Assert.IsFalse(SplitViewSettingsService.TryRead(
                new Dictionary<string, object>(), out _, out _));
        }

        [TestMethod]
        public void TryRead_WrongValueType_ReturnsFalse()
        {
            var settings = new Dictionary<string, object>
            {
                ["SplitViewIsPaneOpen"] = "yes",
                ["SplitViewOpenPaneLength"] = 250.0,
            };

            Assert.IsFalse(SplitViewSettingsService.TryRead(settings, out _, out _));
        }
    }
}

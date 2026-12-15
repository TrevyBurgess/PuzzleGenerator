using Microsoft.VisualStudio.TestTools.UnitTesting;
using PuzzleGenerator.Services;

namespace UnitTestApp
{
    [TestClass]
    public class SodukoSettingsServiceTests
    {
        [TestMethod]
        public void Write_StoresDifficulty()
        {
            var settings = new Dictionary<string, object>();

            SodukoSettingsService.Write(settings, 2);

            Assert.AreEqual(2, settings["SodukoDifficulty"]);
        }

        [TestMethod]
        public void TryRead_RoundTripsDifficulty()
        {
            var settings = new Dictionary<string, object>();
            SodukoSettingsService.Write(settings, 0);

            Assert.IsTrue(SodukoSettingsService.TryRead(settings, out int index));
            Assert.AreEqual(0, index);
        }

        [TestMethod]
        public void TryRead_EmptySettings_ReturnsFalse()
        {
            Assert.IsFalse(SodukoSettingsService.TryRead(new Dictionary<string, object>(), out _));
        }

        [TestMethod]
        public void TryRead_WrongValueType_ReturnsFalse()
        {
            var settings = new Dictionary<string, object> { ["SodukoDifficulty"] = "Easy" };

            Assert.IsFalse(SodukoSettingsService.TryRead(settings, out _));
        }
    }
}

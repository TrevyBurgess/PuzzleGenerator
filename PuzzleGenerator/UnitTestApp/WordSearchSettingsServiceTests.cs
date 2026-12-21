using Microsoft.VisualStudio.TestTools.UnitTesting;
using PuzzleGenerator.Services;

namespace UnitTestApp
{
    [TestClass]
    public class WordSearchSettingsServiceTests
    {
        [TestMethod]
        public void Write_StoresDimensions()
        {
            var settings = new Dictionary<string, object>();

            WordSearchSettingsService.Write(settings, 15, 20);

            Assert.AreEqual(15, settings["WordSearchRows"]);
            Assert.AreEqual(20, settings["WordSearchColumns"]);
        }

        [TestMethod]
        public void TryRead_RoundTripsDimensions()
        {
            var settings = new Dictionary<string, object>();
            WordSearchSettingsService.Write(settings, 15, 20);

            Assert.IsTrue(WordSearchSettingsService.TryRead(settings, out int rows, out int columns));
            Assert.AreEqual(15, rows);
            Assert.AreEqual(20, columns);
        }

        [TestMethod]
        public void TryRead_EmptySettings_ReturnsFalse()
        {
            Assert.IsFalse(WordSearchSettingsService.TryRead(
                new Dictionary<string, object>(), out _, out _));
        }

        [TestMethod]
        public void TryRead_WrongValueType_ReturnsFalse()
        {
            var settings = new Dictionary<string, object>
            {
                ["WordSearchRows"] = "fifteen",
                ["WordSearchColumns"] = 20,
            };

            Assert.IsFalse(WordSearchSettingsService.TryRead(settings, out _, out _));
        }

        [TestMethod]
        public void WriteIncludeWords_StoresFlag()
        {
            var settings = new Dictionary<string, object>();

            WordSearchSettingsService.WriteIncludeWords(settings, true);

            Assert.AreEqual(true, settings["WordSearchIncludeWords"]);
        }

        [TestMethod]
        public void TryReadIncludeWords_RoundTripsFlag()
        {
            var settings = new Dictionary<string, object>();
            WordSearchSettingsService.WriteIncludeWords(settings, true);

            Assert.IsTrue(WordSearchSettingsService.TryReadIncludeWords(settings, out bool includeWords));
            Assert.IsTrue(includeWords);
        }

        [TestMethod]
        public void TryReadIncludeWords_EmptySettings_ReturnsFalse()
        {
            Assert.IsFalse(WordSearchSettingsService.TryReadIncludeWords(
                new Dictionary<string, object>(), out _));
        }

        [TestMethod]
        public void TryReadIncludeWords_WrongValueType_ReturnsFalse()
        {
            var settings = new Dictionary<string, object>
            {
                ["WordSearchIncludeWords"] = "yes",
            };

            Assert.IsFalse(WordSearchSettingsService.TryReadIncludeWords(settings, out _));
        }
    }
}

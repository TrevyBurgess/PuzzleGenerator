using Microsoft.VisualStudio.TestTools.UnitTesting;
using PuzzleGenerator.Services;

namespace UnitTestApp
{
    [TestClass]
    public class PuzzleImageRendererTests
    {
        private static WordSearchResult SmallPuzzle() =>
            new(new char[,] { { 'A', 'B' }, { 'C', 'D' } }, (string[])["AB", "CD"]);

        private static int PngWidth(byte[] png) =>
            (png[16] << 24) | (png[17] << 16) | (png[18] << 8) | png[19];

        private static int PngHeight(byte[] png) =>
            (png[20] << 24) | (png[21] << 16) | (png[22] << 8) | png[23];

        [TestMethod]
        public void RenderPng_ProducesPngAtLeastMinimumWidth()
        {
            var png = PuzzleImageRenderer.RenderPng(SmallPuzzle());

            // PNG magic \x89PNG and the IHDR width (big-endian at offset 16).
            Assert.AreEqual(0x89, png[0]);
            Assert.AreEqual((byte)'P', png[1]);
            Assert.AreEqual((byte)'N', png[2]);
            Assert.AreEqual((byte)'G', png[3]);
            Assert.IsTrue(PngWidth(png) >= 1280, $"width was {PngWidth(png)}");
        }

        [TestMethod]
        public void RenderPng_WiderGrid_StaysAboveMinimumWidth()
        {
            var puzzle = new WordSearchResult(new char[30, 30], Enumerable.Range(1, 30).Select(i => $"W{i}").ToArray());

            var png = PuzzleImageRenderer.RenderPng(puzzle);

            Assert.IsTrue(PngWidth(png) >= 1280, $"width was {PngWidth(png)}");
        }

        [TestMethod]
        public void RenderPng_WordColumns_AddWidthNotHeight()
        {
            var five = new WordSearchResult(new char[5, 5], Enumerable.Range(1, 5).Select(i => $"WORD{i}").ToArray());
            var ten = new WordSearchResult(new char[5, 5], Enumerable.Range(1, 10).Select(i => $"WORD{i}").ToArray());
            var twenty = new WordSearchResult(new char[5, 5], Enumerable.Range(1, 20).Select(i => $"WORD{i}").ToArray());

            var png5 = PuzzleImageRenderer.RenderPng(five, wordsPerColumn: 10);
            var png10 = PuzzleImageRenderer.RenderPng(ten, wordsPerColumn: 10);
            var png20 = PuzzleImageRenderer.RenderPng(twenty, wordsPerColumn: 10);

            // Extra words fill additional columns, not extra rows.
            Assert.AreEqual(PngHeight(png10), PngHeight(png20));
            Assert.IsTrue(PngHeight(png5) < PngHeight(png10));
            Assert.IsTrue(PngWidth(png20) >= 1280, $"width was {PngWidth(png20)}");
        }

        [TestMethod]
        public void RenderPng_WithoutWordList_OmitsWordSection()
        {
            var withWords = PuzzleImageRenderer.RenderPng(SmallPuzzle(), includeWords: true);
            var withoutWords = PuzzleImageRenderer.RenderPng(SmallPuzzle(), includeWords: false);

            Assert.IsTrue(PngHeight(withoutWords) < PngHeight(withWords),
                $"grid-only {PngHeight(withoutWords)} should be shorter than with-words {PngHeight(withWords)}");
        }

        [TestMethod]
        public void RenderPng_NullPuzzle_Throws()
        {
            Assert.ThrowsExactly<ArgumentNullException>(
                () => PuzzleImageRenderer.RenderPng((WordSearchResult)null!));
        }

        [TestMethod]
        public void RenderPng_Sudoku_ProducesPngAtLeastMinimumWidth()
        {
            var puzzle = new SudokuGenerator().Generate(SudokuDifficulty.Hard, new Random(9));

            var png = PuzzleImageRenderer.RenderPng(puzzle);

            Assert.AreEqual(0x89, png[0]);
            Assert.AreEqual((byte)'P', png[1]);
            Assert.IsTrue(PngWidth(png) >= 1280, $"width was {PngWidth(png)}");
        }

        [TestMethod]
        public void RenderPng_SudokuNull_Throws()
        {
            Assert.ThrowsExactly<ArgumentNullException>(
                () => PuzzleImageRenderer.RenderPng((SudokuResult)null!));
        }
    }
}

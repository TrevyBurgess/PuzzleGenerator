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

        [TestMethod]
        public void RenderPng_ProducesPngAtLeastMinimumWidth()
        {
            var png = new PuzzleImageRenderer().RenderPng(SmallPuzzle());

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

            var png = new PuzzleImageRenderer().RenderPng(puzzle);

            Assert.IsTrue(PngWidth(png) >= 1280, $"width was {PngWidth(png)}");
        }

        [TestMethod]
        public void RenderPng_NullPuzzle_Throws()
        {
            Assert.ThrowsExactly<ArgumentNullException>(
                () => new PuzzleImageRenderer().RenderPng((WordSearchResult)null!));
        }

        [TestMethod]
        public void RenderPng_Sudoku_ProducesPngAtLeastMinimumWidth()
        {
            var puzzle = new SudokuGenerator().Generate(SudokuDifficulty.Hard, new Random(9));

            var png = new PuzzleImageRenderer().RenderPng(puzzle);

            Assert.AreEqual(0x89, png[0]);
            Assert.AreEqual((byte)'P', png[1]);
            Assert.IsTrue(PngWidth(png) >= 1280, $"width was {PngWidth(png)}");
        }

        [TestMethod]
        public void RenderPng_SudokuNull_Throws()
        {
            Assert.ThrowsExactly<ArgumentNullException>(
                () => new PuzzleImageRenderer().RenderPng((SudokuResult)null!));
        }
    }
}

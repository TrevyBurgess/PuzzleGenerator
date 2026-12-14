using Microsoft.VisualStudio.TestTools.UnitTesting;
using PuzzleGenerator.Services;

namespace UnitTestApp
{
    [TestClass]
    public class WordSearchGeneratorTests
    {
        private static readonly (int RowDelta, int ColumnDelta)[] s_directions =
        {
            (0, 1), (0, -1), (1, 0), (-1, 0), (1, 1), (1, -1), (-1, 1), (-1, -1),
        };

        [TestMethod]
        public void Generate_ReturnsGridWithRequestedDimensions()
        {
            var grid = Generate("CAT\nDOG", 8, 10);

            Assert.AreEqual(8, grid.GetLength(0));
            Assert.AreEqual(10, grid.GetLength(1));
        }

        [TestMethod]
        public void Generate_PlacesEveryWord()
        {
            var words = new[] { "CAT", "DOG", "BIRD" };
            var grid = Generate(string.Join('\n', words), 8, 8);

            foreach (var word in words)
            {
                Assert.IsTrue(ContainsWord(grid, word), $"Word '{word}' was not placed.");
            }
        }

        [TestMethod]
        public void Generate_FillsEveryCellWithALetter()
        {
            var grid = Generate("CAT", 6, 6);

            foreach (var cell in grid)
            {
                Assert.IsTrue(char.IsLetter(cell) && char.IsUpper(cell));
            }
        }

        [TestMethod]
        public void Generate_EmptyWordList_Throws()
        {
            Assert.ThrowsExactly<InvalidOperationException>(() => Generate("  \n\n", 10, 10));
        }

        [TestMethod]
        public void Generate_WordLongerThanGrid_Throws()
        {
            Assert.ThrowsExactly<InvalidOperationException>(
                () => Generate("SUPERCALIFRAGILISTIC", 5, 5));
        }

        [TestMethod]
        public void Generate_WordTooLong_IsSkippedAndReported()
        {
            var puzzle = GeneratePuzzle("CAT\nSUPERCALIFRAGILISTIC\nDOG", 8, 8);

            CollectionAssert.AreEqual(new List<string> { "CAT", "DOG" }, puzzle.Words.ToList());
            CollectionAssert.AreEqual(
                new List<string> { "SUPERCALIFRAGILISTIC" }, puzzle.UnplacedWords.ToList());
            Assert.IsTrue(ContainsWord(puzzle.Grid, "CAT"));
            Assert.IsTrue(ContainsWord(puzzle.Grid, "DOG"));
        }

        [TestMethod]
        public void Generate_MoreWordsThanFit_PlacesWhatFits()
        {
            // 24 letters can't all fit a 3x6 grid (18 cells).
            var words = new[] { "APPLE", "BERRY", "CHERRY", "GRAPE", "LEMON", "MANGO" };

            var puzzle = GeneratePuzzle(string.Join('\n', words), 3, 6);

            Assert.IsTrue(puzzle.Words.Count > 0, "At least one word should be placed.");
            Assert.IsTrue(puzzle.UnplacedWords.Count > 0, "Not all words can fit a 3x6 grid.");
            var all = puzzle.Words.Concat(puzzle.UnplacedWords).ToList();
            CollectionAssert.AreEquivalent(words.ToList(), all);
            foreach (var word in puzzle.Words)
            {
                Assert.IsTrue(ContainsWord(puzzle.Grid, word), $"Word '{word}' was not placed.");
            }
        }

        [TestMethod]
        public void Generate_WordWithNonLetters_Throws()
        {
            Assert.ThrowsExactly<InvalidOperationException>(() => Generate("ABC123", 10, 10));
        }

        [TestMethod]
        public void Generate_CrAndLfAndCrlfSeparators_PlacesEveryWord()
        {
            // The words TextBox normalizes pasted/loaded text to '\r', and files
            // may carry '\n' or '\r\n' — all must split into separate words.
            var grid = Generate("CAT\rDOG\nFISH\r\nBIRD", 12, 12);

            foreach (var word in new[] { "CAT", "DOG", "FISH", "BIRD" })
            {
                Assert.IsTrue(ContainsWord(grid, word), $"Word '{word}' was not placed.");
            }
        }

        [TestMethod]
        public void Generate_ZeroRows_Throws()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Generate("CAT", 0, 10));
        }

        [TestMethod]
        public void Generate_SameSeed_ProducesSameGrid()
        {
            var first = Generate("CAT\nDOG", 8, 8, seed: 7);
            var second = Generate("CAT\nDOG", 8, 8, seed: 7);

            CollectionAssert.AreEqual(first.Cast<char>().ToList(), second.Cast<char>().ToList());
        }

        [TestMethod]
        public void Generate_ReturnsWordsSortedAlphabetically()
        {
            var puzzle = GeneratePuzzle("ZEBRA\nAPPLE\nMANGO", 12, 12);

            CollectionAssert.AreEqual(
                new List<string> { "APPLE", "MANGO", "ZEBRA" }, puzzle.Words.ToList());
        }

        [TestMethod]
        public void Generate_DedupesWords()
        {
            var puzzle = GeneratePuzzle("CAT\ncat\nCAT", 8, 8);

            CollectionAssert.AreEqual(new List<string> { "CAT" }, puzzle.Words.ToList());
        }

        [TestMethod]
        public void ToText_FormatsSpaceSeparatedRows()
        {
            var grid = new char[,] { { 'A', 'B' }, { 'C', 'D' } };

            Assert.AreEqual("A B\nC D", WordSearchGenerator.ToText(grid));
        }

        private static char[,] Generate(string wordsText, int rows, int columns, int seed = 42)
        {
            return GeneratePuzzle(wordsText, rows, columns, seed).Grid;
        }

        private static WordSearchResult GeneratePuzzle(string wordsText, int rows, int columns, int seed = 42)
        {
            return new WordSearchGenerator().Generate(wordsText, rows, columns, new Random(seed));
        }

        private static bool ContainsWord(char[,] grid, string word)
        {
            int rows = grid.GetLength(0);
            int columns = grid.GetLength(1);
            foreach (var (rowDelta, columnDelta) in s_directions)
            {
                for (int row = 0; row < rows; row++)
                {
                    for (int column = 0; column < columns; column++)
                    {
                        int i = 0;
                        while (i < word.Length
                            && row + rowDelta * i >= 0 && row + rowDelta * i < rows
                            && column + columnDelta * i >= 0 && column + columnDelta * i < columns
                            && grid[row + rowDelta * i, column + columnDelta * i] == word[i])
                        {
                            i++;
                        }
                        if (i == word.Length)
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }
    }
}

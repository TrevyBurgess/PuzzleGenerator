using Microsoft.VisualStudio.TestTools.UnitTesting;
using PuzzleGenerator.Services;

namespace UnitTestApp
{
    [TestClass]
    public class SudokuGeneratorTests
    {
        [TestMethod]
        public void Generate_Returns9x9PuzzleAndSolution()
        {
            var puzzle = GeneratePuzzle(seed: 1);

            Assert.AreEqual(9, puzzle.Puzzle.GetLength(0));
            Assert.AreEqual(9, puzzle.Puzzle.GetLength(1));
            Assert.AreEqual(9, puzzle.Solution.GetLength(0));
            Assert.AreEqual(9, puzzle.Solution.GetLength(1));
        }

        [TestMethod]
        public void Generate_SolutionIsValid()
        {
            var puzzle = GeneratePuzzle(seed: 2);

            for (int i = 0; i < 9; i++)
            {
                CollectionAssert.AreEquivalent(
                    Enumerable.Range(1, 9).ToList(),
                    Enumerable.Range(0, 9).Select(c => puzzle.Solution[i, c]).ToList(),
                    $"Row {i} is not 1-9.");
                CollectionAssert.AreEquivalent(
                    Enumerable.Range(1, 9).ToList(),
                    Enumerable.Range(0, 9).Select(r => puzzle.Solution[r, i]).ToList(),
                    $"Column {i} is not 1-9.");
            }
            for (int boxRow = 0; boxRow < 9; boxRow += 3)
            {
                for (int boxColumn = 0; boxColumn < 9; boxColumn += 3)
                {
                    var box = Enumerable.Range(0, 3)
                        .SelectMany(r => Enumerable.Range(0, 3).Select(c => puzzle.Solution[boxRow + r, boxColumn + c]))
                        .ToList();
                    CollectionAssert.AreEquivalent(Enumerable.Range(1, 9).ToList(), box);
                }
            }
        }

        [TestMethod]
        public void Generate_GivensMatchSolution()
        {
            var puzzle = GeneratePuzzle(seed: 3);

            for (int row = 0; row < 9; row++)
            {
                for (int column = 0; column < 9; column++)
                {
                    if (puzzle.Puzzle[row, column] != 0)
                    {
                        Assert.AreEqual(puzzle.Solution[row, column], puzzle.Puzzle[row, column],
                            $"Given at ({row},{column}) doesn't match the solution.");
                    }
                }
            }
        }

        [TestMethod]
        public void Generate_HasBlanksAndGivens()
        {
            var puzzle = GeneratePuzzle(seed: 4);

            int blanks = puzzle.Puzzle.Cast<int>().Count(c => c == 0);
            Assert.IsGreaterThan(0, blanks, "Puzzle should have empty cells.");
            Assert.IsLessThan(81, blanks, "Puzzle should have given digits.");
        }

        [TestMethod]
        public void Generate_PuzzleHasUniqueSolution()
        {
            var puzzle = GeneratePuzzle(seed: 5);

            Assert.AreEqual(1, SudokuGenerator.CountSolutions(puzzle.Puzzle, limit: 2));
        }

        [TestMethod]
        public void Generate_SameSeed_ProducesSamePuzzle()
        {
            var first = GeneratePuzzle(seed: 7);
            var second = GeneratePuzzle(seed: 7);

            CollectionAssert.AreEqual(
                first.Puzzle.Cast<int>().ToList(), second.Puzzle.Cast<int>().ToList());
        }

        [TestMethod]
        public void Generate_DifferentSeeds_ProduceDifferentPuzzles()
        {
            var first = GeneratePuzzle(seed: 1);
            var second = GeneratePuzzle(seed: 2);

            CollectionAssert.AreNotEqual(
                first.Puzzle.Cast<int>().ToList(), second.Puzzle.Cast<int>().ToList());
        }

        [TestMethod]
        public void Generate_Easy_HasMoreGivensThanHard()
        {
            int easy = Givens(new SudokuGenerator().Generate(SudokuDifficulty.Easy, new Random(11)).Puzzle);
            int medium = Givens(new SudokuGenerator().Generate(SudokuDifficulty.Medium, new Random(11)).Puzzle);
            int hard = Givens(new SudokuGenerator().Generate(SudokuDifficulty.Hard, new Random(11)).Puzzle);

            Assert.IsGreaterThan(medium, easy, "Easy should have more givens than Medium.");
            Assert.IsGreaterThan(hard, medium, "Medium should have more givens than Hard.");
        }

        [TestMethod]
        public void Generate_EachDifficulty_HasUniqueSolution()
        {
            foreach (var difficulty in new[] { SudokuDifficulty.Easy, SudokuDifficulty.Medium, SudokuDifficulty.Hard })
            {
                var puzzle = new SudokuGenerator().Generate(difficulty, new Random(12));

                Assert.AreEqual(1, SudokuGenerator.CountSolutions(puzzle.Puzzle, limit: 2),
                    $"{difficulty} puzzle is not uniquely solvable.");
            }
        }

        [TestMethod]
        public void Generate_InvalidDifficulty_Throws()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(
                () => new SudokuGenerator().Generate((SudokuDifficulty)99, new Random(1)));
        }

        [TestMethod]
        public void CountSolutions_EmptyGrid_FindsAtLeastTwo()
        {
            Assert.AreEqual(2, SudokuGenerator.CountSolutions(new int[9, 9], limit: 2));
        }

        [TestMethod]
        public void CountSolutions_ContradictoryGrid_ReturnsZero()
        {
            var puzzle = new int[9, 9];
            puzzle[0, 0] = 5;
            puzzle[0, 1] = 5; // two 5s in one row — no completion exists

            Assert.AreEqual(0, SudokuGenerator.CountSolutions(puzzle, limit: 2));
        }

        [TestMethod]
        public void CountSolutions_DoesNotModifyInput()
        {
            var puzzle = GeneratePuzzle(seed: 8).Puzzle;
            var before = puzzle.Cast<int>().ToList();

            SudokuGenerator.CountSolutions(puzzle, limit: 2);

            CollectionAssert.AreEqual(before, puzzle.Cast<int>().ToList());
        }

        [TestMethod]
        public void ToText_FormatsBoxedGridWithBlanks()
        {
            var grid = new int[9, 9];
            grid[0, 0] = 5;
            grid[0, 8] = 7;

            var text = SudokuGenerator.ToText(grid);

            var lines = text.Split('\n');
            Assert.AreEqual(19, lines.Length);
            Assert.AreEqual("╔═══╤═══╤═══╦═══╤═══╤═══╦═══╤═══╤═══╗", lines[0]);
            Assert.AreEqual("║ 5 │   │   ║   │   │   ║   │   │ 7 ║", lines[1]);
            Assert.AreEqual("╟───┼───┼───╫───┼───┼───╫───┼───┼───╢", lines[2]);
            Assert.AreEqual("╠═══╪═══╪═══╬═══╪═══╪═══╬═══╪═══╪═══╣", lines[6]);
            Assert.AreEqual("╠═══╪═══╪═══╬═══╪═══╪═══╬═══╪═══╪═══╣", lines[12]);
            Assert.AreEqual("╚═══╧═══╧═══╩═══╧═══╧═══╩═══╧═══╧═══╝", lines[18]);
            Assert.IsTrue(lines.Where(l => l.StartsWith('║')).All(l => l.Length == 37));
        }

        private static int Givens(int[,] puzzle) => puzzle.Cast<int>().Count(c => c != 0);

        private static SudokuResult GeneratePuzzle(int seed)
        {
            return new SudokuGenerator().Generate(SudokuDifficulty.Hard, new Random(seed));
        }
    }
}

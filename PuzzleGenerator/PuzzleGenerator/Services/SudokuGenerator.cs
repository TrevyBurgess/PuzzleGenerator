using System.Numerics;
using System.Text;

namespace PuzzleGenerator.Services
{
    /// <summary>
    /// Builds 9x9 Sudoku puzzles with a unique solution: fills a valid grid via
    /// randomized backtracking, then removes digits one at a time while the
    /// remaining puzzle still has exactly one solution.
    /// </summary>
    public class SudokuGenerator
    {
        public const int Size = 9;

        /// <summary>
        /// Generates a Sudoku puzzle whose empty cells (0) admit exactly one
        /// completion — <see cref="SudokuResult.Solution"/>. Digits are removed
        /// while the puzzle stays uniquely solvable until it reaches the
        /// difficulty's target givens.
        /// </summary>
        public SudokuResult Generate(SudokuDifficulty difficulty, Random? random = null)
        {
            int targetGivens = difficulty switch
            {
                SudokuDifficulty.Easy => 40,
                SudokuDifficulty.Medium => 32,
                SudokuDifficulty.Hard => 26,
                _ => throw new ArgumentOutOfRangeException(nameof(difficulty)),
            };

            random ??= Random.Shared;
            var solution = new int[Size, Size];
            FillGrid(solution, random);

            var puzzle = (int[,])solution.Clone();
            var cells = Enumerable.Range(0, Size * Size).ToList();
            for (int i = cells.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                (cells[i], cells[j]) = (cells[j], cells[i]);
            }

            int givens = Size * Size;
            foreach (int cell in cells)
            {
                if (givens <= targetGivens)
                {
                    break;
                }
                int row = cell / Size;
                int column = cell % Size;
                int value = puzzle[row, column];
                puzzle[row, column] = 0;
                if (CountSolutions(puzzle, limit: 2) == 1)
                {
                    givens--;
                }
                else
                {
                    puzzle[row, column] = value;
                }
            }

            return new SudokuResult(puzzle, solution);
        }

        /// <summary>
        /// Counts the ways <paramref name="puzzle"/> (0 = empty) can be completed,
        /// stopping early once <paramref name="limit"/> solutions are found.
        /// A puzzle whose givens already violate a row/column/box has zero
        /// solutions. The input grid is not modified.
        /// </summary>
        public static int CountSolutions(int[,] puzzle, int limit = int.MaxValue)
        {
            if (!HasValidGivens(puzzle))
            {
                return 0;
            }

            int count = 0;
            Count((int[,])puzzle.Clone());
            return count;

            void Count(int[,] grid)
            {
                if (count >= limit)
                {
                    return;
                }

                // Branch on the empty cell with the fewest legal digits — this
                // prunes the search far more than first-empty ordering, which
                // matters when proving uniqueness on near-minimal puzzles.
                int bestRow = -1;
                int bestColumn = -1;
                int bestMask = 0;
                int bestCandidates = Size + 1;
                for (int row = 0; row < grid.GetLength(0); row++)
                {
                    for (int column = 0; column < grid.GetLength(1); column++)
                    {
                        if (grid[row, column] != 0)
                        {
                            continue;
                        }
                        int mask = CandidateMask(grid, row, column);
                        int candidates = BitOperations.PopCount((uint)mask);
                        if (candidates == 0)
                        {
                            return;
                        }
                        if (candidates < bestCandidates)
                        {
                            bestCandidates = candidates;
                            bestMask = mask;
                            bestRow = row;
                            bestColumn = column;
                        }
                    }
                }
                if (bestRow < 0)
                {
                    count++;
                    return;
                }
                for (int digit = 1; digit <= Size; digit++)
                {
                    if ((bestMask & (1 << digit)) == 0)
                    {
                        continue;
                    }
                    grid[bestRow, bestColumn] = digit;
                    Count(grid);
                    grid[bestRow, bestColumn] = 0;
                    if (count >= limit)
                    {
                        return;
                    }
                }
            }
        }

        /// <summary>
        /// Formats a grid as a standard Sudoku box: every cell is outlined with
        /// light lines and the 3x3 boxes plus the outer frame use heavy lines.
        /// Empty cells are blank.
        /// </summary>
        public static string ToText(int[,] grid)
        {
            int rows = grid.GetLength(0);
            int columns = grid.GetLength(1);
            var builder = new StringBuilder(rows * columns * 4);
            AppendBorder(builder, columns, '╔', '═', '╤', '╦', '╗');
            for (int row = 0; row < rows; row++)
            {
                builder.Append('║');
                for (int column = 0; column < columns; column++)
                {
                    builder.Append(' ');
                    builder.Append(grid[row, column] == 0 ? ' ' : (char)('0' + grid[row, column]));
                    builder.Append(' ');
                    builder.Append(column == columns - 1 ? '║' : (column + 1) % 3 == 0 ? '║' : '│');
                }
                builder.Append('\n');
                if (row < rows - 1)
                {
                    bool boxBoundary = (row + 1) % 3 == 0;
                    AppendBorder(builder, columns,
                        boxBoundary ? '╠' : '╟',
                        boxBoundary ? '═' : '─',
                        boxBoundary ? '╪' : '┼',
                        boxBoundary ? '╬' : '╫',
                        boxBoundary ? '╣' : '╢');
                }
            }
            AppendBorder(builder, columns, '╚', '═', '╧', '╩', '╝', newLine: false);
            return builder.ToString();
        }

        private static void AppendBorder(
            StringBuilder builder, int columns,
            char left, char fill, char thinJunction, char boxJunction, char right,
            bool newLine = true)
        {
            builder.Append(left);
            for (int column = 0; column < columns; column++)
            {
                builder.Append(fill, 3);
                builder.Append(
                    column == columns - 1 ? right : (column + 1) % 3 == 0 ? boxJunction : thinJunction);
            }
            if (newLine)
            {
                builder.Append('\n');
            }
        }

        private static bool FillGrid(int[,] grid, Random random)
        {
            if (!TryFindEmpty(grid, out int row, out int column))
            {
                return true;
            }

            var digits = Enumerable.Range(1, Size).ToList();
            for (int i = digits.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                (digits[i], digits[j]) = (digits[j], digits[i]);
            }

            foreach (int digit in digits)
            {
                if (!CanPlace(grid, row, column, digit))
                {
                    continue;
                }
                grid[row, column] = digit;
                if (FillGrid(grid, random))
                {
                    return true;
                }
                grid[row, column] = 0;
            }
            return false;
        }

        private static bool TryFindEmpty(int[,] grid, out int row, out int column)
        {
            for (row = 0; row < grid.GetLength(0); row++)
            {
                for (column = 0; column < grid.GetLength(1); column++)
                {
                    if (grid[row, column] == 0)
                    {
                        return true;
                    }
                }
            }
            row = column = -1;
            return false;
        }

        /// <summary>Bitmask of digits (bits 1-9) that can legally go in an empty cell.</summary>
        private static int CandidateMask(int[,] grid, int row, int column)
        {
            int used = 0;
            for (int i = 0; i < Size; i++)
            {
                used |= 1 << grid[row, i];
                used |= 1 << grid[i, column];
            }
            int boxRow = row / 3 * 3;
            int boxColumn = column / 3 * 3;
            for (int r = boxRow; r < boxRow + 3; r++)
            {
                for (int c = boxColumn; c < boxColumn + 3; c++)
                {
                    used |= 1 << grid[r, c];
                }
            }
            return ~used & 0x3FE; // bits 1-9
        }

        /// <summary>True when no row, column, or box contains a duplicate given.</summary>
        private static bool HasValidGivens(int[,] puzzle)
        {
            var rows = new int[Size];
            var columns = new int[Size];
            var boxes = new int[Size];
            for (int row = 0; row < Size; row++)
            {
                for (int column = 0; column < Size; column++)
                {
                    int digit = puzzle[row, column];
                    if (digit == 0)
                    {
                        continue;
                    }
                    int bit = 1 << digit;
                    int box = row / 3 * 3 + column / 3;
                    if ((rows[row] & bit) != 0 || (columns[column] & bit) != 0 || (boxes[box] & bit) != 0)
                    {
                        return false;
                    }
                    rows[row] |= bit;
                    columns[column] |= bit;
                    boxes[box] |= bit;
                }
            }
            return true;
        }

        private static bool CanPlace(int[,] grid, int row, int column, int digit)
        {
            for (int i = 0; i < Size; i++)
            {
                if (grid[row, i] == digit || grid[i, column] == digit)
                {
                    return false;
                }
            }
            int boxRow = row / 3 * 3;
            int boxColumn = column / 3 * 3;
            for (int r = boxRow; r < boxRow + 3; r++)
            {
                for (int c = boxColumn; c < boxColumn + 3; c++)
                {
                    if (grid[r, c] == digit)
                    {
                        return false;
                    }
                }
            }
            return true;
        }
    }
}

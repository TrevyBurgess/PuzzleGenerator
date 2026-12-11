using System.Text;

namespace PuzzleGenerator.Services
{
    /// <summary>
    /// Builds word-search grids: places each word in a random direction, then
    /// fills the remaining cells with random letters.
    /// </summary>
    public class WordSearchGenerator
    {
        private const int MaxPlacementAttempts = 1000;

        private static readonly (int RowDelta, int ColumnDelta)[] s_directions =
        {
            (0, 1), (0, -1), (1, 0), (-1, 0), (1, 1), (1, -1), (-1, 1), (-1, -1),
        };

        /// <summary>
        /// Generates a <paramref name="rows"/> by <paramref name="columns"/> grid
        /// containing a random selection of the words in <paramref name="wordsText"/>
        /// (one word per line). Words are tried once each in random order until no
        /// more fit; words that can't be placed are skipped and reported in
        /// <see cref="WordSearchResult.UnplacedWords"/>.
        /// </summary>
        /// <returns>
        /// The grid, the words placed in it, and the words left out — each sorted
        /// alphabetically.
        /// </returns>
        /// <exception cref="InvalidOperationException">
        /// The word list is empty, a word contains non-letters, or none of the
        /// words could be placed in the requested grid.
        /// </exception>
        public WordSearchResult Generate(string wordsText, int rows, int columns, Random? random = null)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(rows);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(columns);

            var words = (wordsText ?? string.Empty)
                .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(word => word.ToUpperInvariant())
                .Distinct()
                .ToList();

            if (words.Count == 0)
            {
                throw new InvalidOperationException("Add at least one word to generate a puzzle.");
            }
            foreach (var word in words)
            {
                if (!word.All(char.IsLetter))
                {
                    throw new InvalidOperationException($"'{word}' contains characters that aren't letters.");
                }
            }

            random ??= Random.Shared;
            var grid = new char[rows, columns];
            int longestFit = Math.Max(rows, columns);

            Shuffle(words, random);
            var placed = new List<string>(words.Count);
            var unplaced = new List<string>();
            foreach (var word in words)
            {
                if (word.Length <= longestFit && TryPlace(grid, word, random))
                {
                    placed.Add(word);
                }
                else
                {
                    unplaced.Add(word);
                }
            }

            if (placed.Count == 0)
            {
                throw new InvalidOperationException(
                    $"None of the words fit in a {rows} by {columns} grid. Try a larger grid or shorter words.");
            }

            for (int row = 0; row < rows; row++)
            {
                for (int column = 0; column < columns; column++)
                {
                    if (grid[row, column] == '\0')
                    {
                        grid[row, column] = (char)('A' + random.Next(26));
                    }
                }
            }

            return new WordSearchResult(grid, placed.Order(StringComparer.Ordinal).ToArray())
            {
                UnplacedWords = unplaced.Order(StringComparer.Ordinal).ToArray(),
            };
        }

        private static void Shuffle(List<string> words, Random random)
        {
            for (int i = words.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                (words[i], words[j]) = (words[j], words[i]);
            }
        }

        /// <summary>Formats a grid as space-separated letters, one row per line.</summary>
        public static string ToText(char[,] grid)
        {
            int rows = grid.GetLength(0);
            int columns = grid.GetLength(1);
            var builder = new StringBuilder(rows * columns * 2);
            for (int row = 0; row < rows; row++)
            {
                for (int column = 0; column < columns; column++)
                {
                    if (column > 0)
                    {
                        builder.Append(' ');
                    }
                    builder.Append(grid[row, column]);
                }
                if (row < rows - 1)
                {
                    builder.Append('\n');
                }
            }
            return builder.ToString();
        }

        private static bool TryPlace(char[,] grid, string word, Random random)
        {
            int rows = grid.GetLength(0);
            int columns = grid.GetLength(1);
            for (int attempt = 0; attempt < MaxPlacementAttempts; attempt++)
            {
                var (rowDelta, columnDelta) = s_directions[random.Next(s_directions.Length)];
                int row = random.Next(rows);
                int column = random.Next(columns);
                if (!CanPlace(grid, word, row, column, rowDelta, columnDelta))
                {
                    continue;
                }
                for (int i = 0; i < word.Length; i++)
                {
                    grid[row + rowDelta * i, column + columnDelta * i] = word[i];
                }
                return true;
            }
            return false;
        }

        private static bool CanPlace(char[,] grid, string word, int row, int column, int rowDelta, int columnDelta)
        {
            int endRow = row + rowDelta * (word.Length - 1);
            int endColumn = column + columnDelta * (word.Length - 1);
            if (endRow < 0 || endRow >= grid.GetLength(0) || endColumn < 0 || endColumn >= grid.GetLength(1))
            {
                return false;
            }
            for (int i = 0; i < word.Length; i++)
            {
                char cell = grid[row + rowDelta * i, column + columnDelta * i];
                if (cell != '\0' && cell != word[i])
                {
                    return false;
                }
            }
            return true;
        }
    }
}

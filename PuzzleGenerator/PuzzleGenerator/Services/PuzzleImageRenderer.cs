using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;

namespace PuzzleGenerator.Services
{
    /// <summary>
    /// Renders generated puzzles to PNG bytes: a word-search grid plus word
    /// list, or a Sudoku grid with heavy 3x3 box lines.
    /// </summary>
    public class PuzzleImageRenderer
    {
        private const int Margin = 24;
        private const int MinimumCellSize = 32;
        private const int SectionGap = 16;
        private const int GridLineWidth = 1;
        private const int BoxLineWidth = 4;

        /// <summary>
        /// Renders <paramref name="puzzle"/> to PNG bytes at least
        /// <paramref name="minimumWidth"/> pixels wide. Cells are outlined with
        /// thin lines and the 3x3 boxes and outer frame with thick ones.
        /// </summary>
        public static byte[] RenderPng(SudokuResult puzzle, int minimumWidth = 1280)
        {
            ArgumentNullException.ThrowIfNull(puzzle);
            int rows = puzzle.Puzzle.GetLength(0);
            int columns = puzzle.Puzzle.GetLength(1);

            int cellSize = Math.Max(MinimumCellSize, (int)Math.Ceiling((minimumWidth - 2 * Margin) / (double)columns));
            int gridWidth = cellSize * columns;
            int gridHeight = cellSize * rows;
            int width = Math.Max(minimumWidth, gridWidth + 2 * Margin);
            int height = Margin + gridHeight + Margin;
            int gridLeft = (width - gridWidth) / 2;

            using var cellFont = new Font("Consolas", cellSize * 0.55f, FontStyle.Bold, GraphicsUnit.Pixel);
            using var bitmap = new Bitmap(width, height);
            using var graphics = Graphics.FromImage(bitmap);
            graphics.Clear(Color.White);
            graphics.TextRenderingHint = TextRenderingHint.AntiAlias;

            using var letterBrush = new SolidBrush(Color.Black);
            using var cellPen = new Pen(Color.FromArgb(0xBB, 0xBB, 0xBB), GridLineWidth);
            using var boxPen = new Pen(Color.Black, BoxLineWidth);
            using var centered = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

            for (int row = 0; row < rows; row++)
            {
                for (int column = 0; column < columns; column++)
                {
                    if (puzzle.Puzzle[row, column] == 0)
                    {
                        continue;
                    }
                    var cell = new RectangleF(gridLeft + column * cellSize, Margin + row * cellSize, cellSize, cellSize);
                    graphics.DrawString(puzzle.Puzzle[row, column].ToString(), cellFont, letterBrush, cell, centered);
                }
            }

            for (int column = 0; column <= columns; column++)
            {
                float x = gridLeft + column * cellSize;
                var pen = column % 3 == 0 ? boxPen : cellPen;
                graphics.DrawLine(pen, x, Margin, x, Margin + gridHeight);
            }
            for (int row = 0; row <= rows; row++)
            {
                float y = Margin + row * cellSize;
                var pen = row % 3 == 0 ? boxPen : cellPen;
                graphics.DrawLine(pen, gridLeft, y, gridLeft + gridWidth, y);
            }

            using var output = new MemoryStream();
            bitmap.Save(output, ImageFormat.Png);
            return output.ToArray();
        }

        /// <summary>
        /// Renders <paramref name="puzzle"/> to PNG bytes at least
        /// <paramref name="minimumWidth"/> pixels wide. When
        /// <paramref name="includeWords"/> is true the "Words to find"
        /// list is drawn below the grid as bulleted columns of
        /// <paramref name="wordsPerColumn"/> words each.
        /// </summary>
        public static byte[] RenderPng(WordSearchResult puzzle, int minimumWidth = 1280, bool includeWords = true, int wordsPerColumn = 10)
        {
            ArgumentNullException.ThrowIfNull(puzzle);
            int rows = puzzle.Grid.GetLength(0);
            int columns = puzzle.Grid.GetLength(1);

            int cellSize = Math.Max(MinimumCellSize, (int)Math.Ceiling((minimumWidth - 2 * Margin) / (double)columns));
            int gridWidth = cellSize * columns;
            int gridHeight = cellSize * rows;
            int width = Math.Max(minimumWidth, gridWidth + 2 * Margin);

            using var cellFont = new Font("Consolas", cellSize * 0.5f, FontStyle.Bold, GraphicsUnit.Pixel);
            using var headerFont = new Font("Segoe UI", Math.Max(18f, cellSize * 0.35f), FontStyle.Bold, GraphicsUnit.Pixel);
            using var wordFont = new Font("Segoe UI", Math.Max(16f, cellSize * 0.3f), FontStyle.Regular, GraphicsUnit.Pixel);

            const string headerText = "Words to find";
            var headerSize = SizeF.Empty;
            float lineHeight = 0;
            float columnWidth = 0;
            int rowCount = 0;
            if (includeWords)
            {
                using var measureBitmap = new Bitmap(1, 1);
                using var measureGraphics = Graphics.FromImage(measureBitmap);
                headerSize = measureGraphics.MeasureString(headerText, headerFont);
                if (puzzle.Words.Count > 0)
                {
                    lineHeight = measureGraphics.MeasureString("Wg", wordFont).Height;
                    columnWidth = puzzle.Words
                        .Select(w => measureGraphics.MeasureString("○ " + w, wordFont).Width)
                        .Max() + SectionGap;
                    rowCount = Math.Min(wordsPerColumn, puzzle.Words.Count);
                    int columnCount = (int)Math.Ceiling(puzzle.Words.Count / (double)wordsPerColumn);
                    width = Math.Max(width, (int)Math.Ceiling(columnCount * columnWidth) + 2 * Margin);
                }
            }
            int height = Margin + gridHeight + Margin
                + (includeWords
                    ? SectionGap + (int)Math.Ceiling(headerSize.Height + rowCount * lineHeight)
                    : 0);

            using var bitmap = new Bitmap(width, height);
            using var graphics = Graphics.FromImage(bitmap);
            graphics.Clear(Color.White);
            graphics.TextRenderingHint = TextRenderingHint.AntiAlias;

            using var letterBrush = new SolidBrush(Color.Black);
            using var wordBrush = new SolidBrush(Color.FromArgb(0x33, 0x33, 0x33));
            using var linePen = new Pen(Color.FromArgb(0xDD, 0xDD, 0xDD), GridLineWidth);
            using var centered = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            for (int row = 0; row < rows; row++)
            {
                for (int column = 0; column < columns; column++)
                {
                    var cell = new RectangleF(Margin + column * cellSize, Margin + row * cellSize, cellSize, cellSize);
                    graphics.DrawRectangle(linePen, cell.X, cell.Y, cell.Width, cell.Height);
                    graphics.DrawString(puzzle.Grid[row, column].ToString(), cellFont, letterBrush, cell, centered);
                }
            }

            if (includeWords)
            {
                float y = Margin + gridHeight + SectionGap;
                graphics.DrawString(headerText, headerFont, letterBrush, Margin, y);
                float listTop = y + headerSize.Height;
                for (int i = 0; i < puzzle.Words.Count; i++)
                {
                    int column = i / wordsPerColumn;
                    int row = i % wordsPerColumn;
                    graphics.DrawString("○ " + puzzle.Words[i], wordFont, wordBrush,
                        Margin + column * columnWidth, listTop + row * lineHeight);
                }
            }

            using var output = new MemoryStream();
            bitmap.Save(output, ImageFormat.Png);
            return output.ToArray();
        }
    }
}

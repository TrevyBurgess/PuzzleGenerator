using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;

namespace PuzzleGenerator.Services
{
    /// <summary>
    /// Renders a generated word-search puzzle — the letter grid plus the
    /// alphabetically sorted word list — to PNG bytes.
    /// </summary>
    public class PuzzleImageRenderer
    {
        private const int Margin = 24;
        private const int MinimumCellSize = 32;
        private const int SectionGap = 16;
        private const int GridLineWidth = 1;

        /// <summary>
        /// Renders <paramref name="puzzle"/> to PNG bytes at least
        /// <paramref name="minimumWidth"/> pixels wide.
        /// </summary>
        public byte[] RenderPng(WordSearchResult puzzle, int minimumWidth = 1280)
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

            const string headerText = "Words in this puzzle";
            var wordList = string.Join(", ", puzzle.Words);
            int textWidth = width - 2 * Margin;
            using var measureBitmap = new Bitmap(1, 1);
            using var measureGraphics = Graphics.FromImage(measureBitmap);
            var headerSize = measureGraphics.MeasureString(headerText, headerFont, textWidth);
            var listSize = measureGraphics.MeasureString(wordList, wordFont, textWidth);
            int height = Margin + gridHeight + SectionGap
                + (int)Math.Ceiling(headerSize.Height + listSize.Height) + Margin;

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

            float y = Margin + gridHeight + SectionGap;
            graphics.DrawString(headerText, headerFont, letterBrush, Margin, y);
            graphics.DrawString(wordList, wordFont, wordBrush,
                new RectangleF(Margin, y + headerSize.Height, textWidth, listSize.Height));

            using var output = new MemoryStream();
            bitmap.Save(output, ImageFormat.Png);
            return output.ToArray();
        }
    }
}

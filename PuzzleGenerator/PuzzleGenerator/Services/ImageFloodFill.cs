using System.Drawing;
using System.Drawing.Imaging;

namespace PuzzleGenerator.Services
{
    /// <summary>
    /// Paint-bucket fill: flood-fills the region of same-colored pixels
    /// connected to a chosen origin with a solid color.
    /// </summary>
    public static class ImageFloodFill
    {
        /// <summary>
        /// Returns PNG bytes for <paramref name="imageData"/> with the region
        /// connected to (<paramref name="x"/>, <paramref name="y"/>) filled with
        /// <paramref name="fillColor"/>. A pixel joins the region when each of
        /// its channels is within <paramref name="tolerance"/> of the origin
        /// pixel's color (exact match at tolerance 0, like MS Paint).
        /// </summary>
        public static byte[] Fill(byte[] imageData, int x, int y, Color fillColor, int tolerance = 0)
        {
            ArgumentNullException.ThrowIfNull(imageData);
            using var source = new Bitmap(new MemoryStream(imageData));
            int width = source.Width;
            int height = source.Height;
            if (x < 0 || x >= width || y < 0 || y >= height)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(x), $"Fill origin ({x}, {y}) is outside the {width}x{height} image.");
            }

            using var bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb);
            using (var graphics = Graphics.FromImage(bitmap))
            {
                graphics.DrawImageUnscaled(source, 0, 0);
            }

            var rect = new Rectangle(0, 0, width, height);
            var data = bitmap.LockBits(rect, ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
            try
            {
                var pixels = new byte[data.Stride * height];
                System.Runtime.InteropServices.Marshal.Copy(data.Scan0, pixels, 0, pixels.Length);

                int Index(int px, int py) => py * data.Stride + px * 4;
                int origin = Index(x, y);
                byte tb = pixels[origin], tg = pixels[origin + 1], tr = pixels[origin + 2], ta = pixels[origin + 3];
                bool Matches(int i) =>
                    Math.Abs(pixels[i] - tb) <= tolerance
                    && Math.Abs(pixels[i + 1] - tg) <= tolerance
                    && Math.Abs(pixels[i + 2] - tr) <= tolerance
                    && Math.Abs(pixels[i + 3] - ta) <= tolerance;

                var visited = new bool[width * height];
                var stack = new Stack<(int X, int Y)>();
                void Push(int px, int py)
                {
                    if (px < 0 || px >= width || py < 0 || py >= height
                        || visited[py * width + px] || !Matches(Index(px, py)))
                    {
                        return;
                    }
                    visited[py * width + px] = true;
                    stack.Push((px, py));
                }
                Push(x, y);

                while (stack.Count > 0)
                {
                    var (px, py) = stack.Pop();
                    int i = Index(px, py);
                    pixels[i] = fillColor.B;
                    pixels[i + 1] = fillColor.G;
                    pixels[i + 2] = fillColor.R;
                    pixels[i + 3] = fillColor.A;
                    Push(px - 1, py);
                    Push(px + 1, py);
                    Push(px, py - 1);
                    Push(px, py + 1);
                }

                System.Runtime.InteropServices.Marshal.Copy(pixels, 0, data.Scan0, pixels.Length);
            }
            finally
            {
                bitmap.UnlockBits(data);
            }

            using var output = new MemoryStream();
            bitmap.Save(output, ImageFormat.Png);
            return output.ToArray();
        }
    }
}

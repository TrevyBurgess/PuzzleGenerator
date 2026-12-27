using System.Drawing;
using System.Drawing.Imaging;

namespace PuzzleGenerator.Services
{
    /// <summary>
    /// Removes the background of an image by flood-filling from the edges
    /// outward: the average corner color is treated as the background and
    /// every pixel connected to the border within a tolerance becomes
    /// transparent. Pixels of the same color that are not connected to the
    /// border (e.g. a white hole inside a foreground object) are kept.
    /// </summary>
    public static class ImageBackgroundRemover
    {
        /// <summary>
        /// Returns PNG bytes for <paramref name="imageData"/> with the
        /// border-connected background made transparent.
        /// </summary>
        public static byte[] RemoveBackground(byte[] imageData, int tolerance = 40)
        {
            ArgumentNullException.ThrowIfNull(imageData);
            using var source = new Bitmap(new MemoryStream(imageData));
            int width = source.Width;
            int height = source.Height;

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

                var (r, g, b) = AverageCorners(pixels, data.Stride, width, height);
                bool WithinTolerance(int i) =>
                    Math.Abs(pixels[i] - b) <= tolerance
                    && Math.Abs(pixels[i + 1] - g) <= tolerance
                    && Math.Abs(pixels[i + 2] - r) <= tolerance;

                int Index(int x, int y) => y * data.Stride + x * 4;

                var visited = new bool[width * height];
                var stack = new Stack<(int X, int Y)>();
                void Push(int x, int y)
                {
                    if (x < 0 || x >= width || y < 0 || y >= height || visited[y * width + x])
                    {
                        return;
                    }
                    visited[y * width + x] = true;
                    stack.Push((x, y));
                }
                for (int x = 0; x < width; x++)
                {
                    if (WithinTolerance(Index(x, 0))) Push(x, 0);
                    if (WithinTolerance(Index(x, height - 1))) Push(x, height - 1);
                }
                for (int y = 0; y < height; y++)
                {
                    if (WithinTolerance(Index(0, y))) Push(0, y);
                    if (WithinTolerance(Index(width - 1, y))) Push(width - 1, y);
                }

                while (stack.Count > 0)
                {
                    var (x, y) = stack.Pop();
                    int i = Index(x, y);
                    pixels[i + 3] = 0;
                    if (x > 0 && WithinTolerance(Index(x - 1, y))) Push(x - 1, y);
                    if (x < width - 1 && WithinTolerance(Index(x + 1, y))) Push(x + 1, y);
                    if (y > 0 && WithinTolerance(Index(x, y - 1))) Push(x, y - 1);
                    if (y < height - 1 && WithinTolerance(Index(x, y + 1))) Push(x, y + 1);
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

        private static (int R, int G, int B) AverageCorners(byte[] pixels, int stride, int width, int height)
        {
            (int X, int Y)[] corners = { (0, 0), (width - 1, 0), (0, height - 1), (width - 1, height - 1) };
            int r = 0, g = 0, b = 0;
            foreach (var (x, y) in corners)
            {
                int i = y * stride + x * 4;
                b += pixels[i];
                g += pixels[i + 1];
                r += pixels[i + 2];
            }
            return (r / 4, g / 4, b / 4);
        }
    }
}

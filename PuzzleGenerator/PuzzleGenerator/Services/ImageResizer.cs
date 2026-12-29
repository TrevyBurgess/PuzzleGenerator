using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace PuzzleGenerator.Services
{
    /// <summary>
    /// Resizes an image to new pixel dimensions and returns PNG bytes.
    /// </summary>
    public static class ImageResizer
    {
        /// <summary>Largest allowed width or height, guarding against runaway allocations.</summary>
        public const int MaxDimension = 10000;

        /// <summary>Returns the pixel dimensions of the encoded image.</summary>
        public static (int Width, int Height) GetDimensions(byte[] imageData)
        {
            ArgumentNullException.ThrowIfNull(imageData);
            using var bitmap = new Bitmap(new MemoryStream(imageData));
            return (bitmap.Width, bitmap.Height);
        }

        /// <summary>
        /// Returns PNG bytes for <paramref name="imageData"/> scaled to
        /// <paramref name="width"/> x <paramref name="height"/> pixels.
        /// </summary>
        public static byte[] Resize(byte[] imageData, int width, int height)
        {
            ArgumentNullException.ThrowIfNull(imageData);
            if (width < 1 || width > MaxDimension || height < 1 || height > MaxDimension)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(width), $"Width and height must be between 1 and {MaxDimension} pixels.");
            }
            using var source = new Bitmap(new MemoryStream(imageData));
            using var bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb);
            using (var graphics = Graphics.FromImage(bitmap))
            {
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.DrawImage(source, 0, 0, width, height);
            }
            using var output = new MemoryStream();
            bitmap.Save(output, ImageFormat.Png);
            return output.ToArray();
        }
    }
}

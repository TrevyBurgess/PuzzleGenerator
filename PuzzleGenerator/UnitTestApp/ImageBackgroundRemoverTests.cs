using System.Drawing;
using System.Drawing.Imaging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PuzzleGenerator.Services;

namespace UnitTestApp
{
    [TestClass]
    public class ImageBackgroundRemoverTests
    {
        private static byte[] MakePng(Action<Graphics> draw, int width = 8, int height = 8)
        {
            using var bitmap = new Bitmap(width, height);
            using var graphics = Graphics.FromImage(bitmap);
            graphics.Clear(Color.White);
            draw(graphics);
            using var stream = new MemoryStream();
            bitmap.Save(stream, ImageFormat.Png);
            return stream.ToArray();
        }

        private static Bitmap Decode(byte[] png) => new(new MemoryStream(png));

        [TestMethod]
        public void RemoveBackground_ReturnsPng()
        {
            var png = ImageBackgroundRemover.RemoveBackground(MakePng(_ => { }));

            Assert.AreEqual(0x89, png[0]);
            Assert.AreEqual((byte)'P', png[1]);
        }

        [TestMethod]
        public void RemoveBackground_RemovesBorderConnectedBackground()
        {
            var input = MakePng(g => g.FillRectangle(Brushes.Red, 2, 2, 4, 4));

            using var result = Decode(ImageBackgroundRemover.RemoveBackground(input));

            Assert.AreEqual(0, result.GetPixel(0, 0).A);
            Assert.AreEqual(0, result.GetPixel(7, 7).A);
            Assert.AreEqual(255, result.GetPixel(4, 4).A);
        }

        [TestMethod]
        public void RemoveBackground_KeepsUnconnectedSameColorRegion()
        {
            // A white hole fully enclosed by a red box must not be removed.
            var input = MakePng(g =>
            {
                g.FillRectangle(Brushes.Red, 1, 1, 6, 6);
                g.FillRectangle(Brushes.White, 3, 3, 2, 2);
            });

            using var result = Decode(ImageBackgroundRemover.RemoveBackground(input));

            Assert.AreEqual(0, result.GetPixel(0, 0).A);
            Assert.AreEqual(255, result.GetPixel(4, 4).A);
        }

        [TestMethod]
        public void RemoveBackground_InvalidBytes_Throws()
        {
            Assert.ThrowsExactly<ArgumentException>(
                () => ImageBackgroundRemover.RemoveBackground(new byte[] { 1, 2, 3, 4 }));
        }

        [TestMethod]
        public void RemoveBackground_NullBytes_Throws()
        {
            Assert.ThrowsExactly<ArgumentNullException>(
                () => ImageBackgroundRemover.RemoveBackground(null!));
        }
    }
}

using System.Drawing;
using System.Drawing.Imaging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PuzzleGenerator.Services;

namespace UnitTestApp
{
    [TestClass]
    public class ImageResizerTests
    {
        private static byte[] MakePng(int width = 8, int height = 4)
        {
            using var bitmap = new Bitmap(width, height);
            using var graphics = Graphics.FromImage(bitmap);
            graphics.Clear(Color.White);
            graphics.FillRectangle(Brushes.Red, 1, 1, width - 2, height - 2);
            using var stream = new MemoryStream();
            bitmap.Save(stream, ImageFormat.Png);
            return stream.ToArray();
        }

        [TestMethod]
        public void GetDimensions_ReturnsPixelSize()
        {
            Assert.AreEqual((8, 4), ImageResizer.GetDimensions(MakePng()));
        }

        [TestMethod]
        public void Resize_ProducesPngAtTargetSize()
        {
            var resized = ImageResizer.Resize(MakePng(), 20, 10);

            Assert.AreEqual(0x89, resized[0]);
            Assert.AreEqual((byte)'P', resized[1]);
            Assert.AreEqual((20, 10), ImageResizer.GetDimensions(resized));
        }

        [TestMethod]
        public void Resize_Upscale_KeepsAspectIndependentDimensions()
        {
            var resized = ImageResizer.Resize(MakePng(), 16, 16);

            Assert.AreEqual((16, 16), ImageResizer.GetDimensions(resized));
        }

        [TestMethod]
        public void Resize_NullBytes_Throws()
        {
            Assert.ThrowsExactly<ArgumentNullException>(() => ImageResizer.Resize(null!, 4, 4));
        }

        [TestMethod]
        public void Resize_InvalidBytes_Throws()
        {
            Assert.Throws<Exception>(() => ImageResizer.Resize(new byte[] { 1, 2, 3 }, 4, 4));
        }

        [TestMethod]
        public void Resize_NonPositiveDimensions_Throw()
        {
            var png = MakePng();
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ImageResizer.Resize(png, 0, 4));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ImageResizer.Resize(png, 4, -1));
        }

        [TestMethod]
        public void Resize_OverMaxDimension_Throws()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(
                () => ImageResizer.Resize(MakePng(), ImageResizer.MaxDimension + 1, 4));
        }
    }
}

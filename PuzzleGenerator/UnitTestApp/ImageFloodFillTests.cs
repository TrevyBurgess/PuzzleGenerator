using System.Drawing;
using System.Drawing.Imaging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PuzzleGenerator.Services;

namespace UnitTestApp
{
    [TestClass]
    public class ImageFloodFillTests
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
        public void Fill_ReturnsPng()
        {
            var png = ImageFloodFill.Fill(MakePng(_ => { }), 4, 4, Color.Blue);

            Assert.AreEqual(0x89, png[0]);
            Assert.AreEqual((byte)'P', png[1]);
        }

        [TestMethod]
        public void Fill_FillsConnectedRegionOnly()
        {
            // Red divider splits the white background; fill one side only.
            var input = MakePng(g => g.FillRectangle(Brushes.Red, 3, 0, 2, 8));

            using var result = Decode(ImageFloodFill.Fill(input, 1, 4, Color.Blue));

            Assert.AreEqual(Color.Blue.ToArgb(), result.GetPixel(1, 4).ToArgb());
            Assert.AreEqual(Color.Blue.ToArgb(), result.GetPixel(0, 7).ToArgb());
            Assert.AreEqual(Color.Red.ToArgb(), result.GetPixel(4, 4).ToArgb());
            Assert.AreEqual(Color.White.ToArgb(), result.GetPixel(7, 4).ToArgb());
        }

        [TestMethod]
        public void Fill_DoesNotCrossThinBarrier()
        {
            // Single red column; fill left side, right side stays white.
            var input = MakePng(g => g.FillRectangle(Brushes.Red, 4, 0, 1, 8));

            using var result = Decode(ImageFloodFill.Fill(input, 0, 0, Color.Green));

            Assert.AreEqual(Color.Green.ToArgb(), result.GetPixel(3, 7).ToArgb());
            Assert.AreEqual(Color.White.ToArgb(), result.GetPixel(5, 7).ToArgb());
        }

        [TestMethod]
        public void Fill_ToleranceFillsNearMissPixels()
        {
            // A slightly off-white pixel sits inside the region; exact match
            // (tolerance 0) would stop there, tolerance 2 fills through it.
            var input = MakePng(g =>
            {
                g.FillRectangle(Brushes.Red, 2, 2, 4, 4);
                g.FillRectangle(Brushes.White, 3, 3, 2, 2);
                g.FillRectangle(new SolidBrush(Color.FromArgb(254, 254, 254)), 4, 0, 1, 8);
            });

            using var strict = Decode(ImageFloodFill.Fill(input, 0, 0, Color.Blue));
            Assert.AreEqual(Color.White.ToArgb(), strict.GetPixel(6, 0).ToArgb());

            using var loose = Decode(ImageFloodFill.Fill(input, 0, 0, Color.Blue, tolerance: 2));
            Assert.AreEqual(Color.Blue.ToArgb(), loose.GetPixel(6, 0).ToArgb());
        }

        [TestMethod]
        public void Fill_OriginOutside_Throws()
        {
            var png = MakePng(_ => { });
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ImageFloodFill.Fill(png, -1, 0, Color.Blue));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ImageFloodFill.Fill(png, 0, 8, Color.Blue));
        }

        [TestMethod]
        public void Fill_NullBytes_Throws()
        {
            Assert.ThrowsExactly<ArgumentNullException>(() => ImageFloodFill.Fill(null!, 0, 0, Color.Blue));
        }
    }
}

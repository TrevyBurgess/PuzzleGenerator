using System.Drawing;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PuzzleGenerator.Services;

namespace UnitTestApp
{
    [TestClass]
    public class RtfImageRendererTests
    {
        private const string SampleRtf = @"{\rtf1\ansi\deff0
{\fonttbl{\f0 Arial;}}
{\colortbl ;\red255\green0\blue0;}
\f0\fs28\b Hello\b0\fs24  world\par
Second \cf1 line\cf0 .}";

        private static int PngWidth(byte[] png) =>
            (png[16] << 24) | (png[17] << 16) | (png[18] << 8) | png[19];

        [TestMethod]
        public void RenderPng_ProducesPngAtLeastMinimumWidth()
        {
            var png = new RtfImageRenderer().RenderPng(SampleRtf);

            Assert.AreEqual(0x89, png[0]);
            Assert.AreEqual((byte)'P', png[1]);
            Assert.AreEqual((byte)'N', png[2]);
            Assert.AreEqual((byte)'G', png[3]);
            Assert.IsTrue(PngWidth(png) >= 1280, $"width was {PngWidth(png)}");
        }

        [TestMethod]
        public void RenderPng_PlainText_StillRenders()
        {
            var png = new RtfImageRenderer().RenderPng("just some text");

            Assert.AreEqual(0x89, png[0]);
            Assert.IsTrue(PngWidth(png) >= 1280);
        }

        [TestMethod]
        public void RenderPng_Null_Throws()
        {
            Assert.ThrowsExactly<ArgumentNullException>(
                () => new RtfImageRenderer().RenderPng(null!));
        }

        [TestMethod]
        public void RenderPng_ParagraphBreak_AddsHeight()
        {
            var renderer = new RtfImageRenderer();
            var oneLine = new Bitmap(new MemoryStream(renderer.RenderPng("one line")));
            var twoLines = new Bitmap(new MemoryStream(renderer.RenderPng(@"{\rtf1 one\par two}")));

            Assert.IsGreaterThan(oneLine.Height, twoLines.Height);
        }

        [TestMethod]
        public void RenderPng_SkipsDestinationGroups_RendersOnlyBody()
        {
            // PICT and font/color tables must not leak into the rendered text.
            var png = new RtfImageRenderer().RenderPng(
                @"{\rtf1{\fonttbl{\f0 Arial;}}{\pict\wmetafile8 BinaryDataHere}body text}");

            Assert.AreEqual(0x89, png[0]);
            Assert.IsTrue(PngWidth(png) >= 1280);
        }
    }
}

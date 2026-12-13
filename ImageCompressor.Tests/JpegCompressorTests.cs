using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using ImageCompressor.Compression;

namespace ImageCompressor.Tests;

[TestClass]
public sealed class JpegCompressorTests
{
    [TestMethod]
    public void Compress_ReturnsJpegEncodedBytes()
    {
        byte[] compressed = new JpegCompressor { Quality = 80 }.Compress(CreateSampleImageStream());

        Assert.IsTrue(compressed.Length > 2);
        Assert.AreEqual(0xFF, compressed[0]);
        Assert.AreEqual(0xD8, compressed[1]);

        using MemoryStream outputStream = new(compressed);
        using System.Drawing.Bitmap result = new(outputStream);
        Assert.AreEqual(ImageFormat.Jpeg.Guid, result.RawFormat.Guid);
    }

    [TestMethod]
    public void Quality_DefaultsTo100()
    {
        JpegCompressor compressor = new();

        Assert.AreEqual(100, compressor.Quality);
    }

    [TestMethod]
    public void Compress_RejectsQualityOutsideSupportedRange()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(
            () => new JpegCompressor { Quality = 0 }.Compress(CreateSampleImageStream()));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(
            () => new JpegCompressor { Quality = 101 }.Compress(CreateSampleImageStream()));
    }

    [TestMethod]
    public void Compress_RejectsStreamThatIsNotAnImage()
    {
        byte[] notAnImage = [1, 2, 3, 4, 5];

        Assert.ThrowsExactly<InvalidOperationException>(
            () => new JpegCompressor().Compress(new MemoryStream(notAnImage)));
    }

    [TestMethod]
    public void Compress_LowerQualityProducesSmallerOutput()
    {
        byte[] highQuality = new JpegCompressor { Quality = 95 }.Compress(CreateSampleImageStream());
        byte[] lowQuality = new JpegCompressor { Quality = 10 }.Compress(CreateSampleImageStream());

        Assert.IsTrue(lowQuality.Length < highQuality.Length);
    }

    private static MemoryStream CreateSampleImageStream()
    {
        using System.Drawing.Bitmap bitmap = new(240, 180, System.Drawing.Imaging.PixelFormat.Format32bppArgb);

        using (Graphics graphics = Graphics.FromImage(bitmap))
        {
            using LinearGradientBrush brush = new(
                new Rectangle(0, 0, bitmap.Width, bitmap.Height),
                System.Drawing.Color.MidnightBlue,
                System.Drawing.Color.Orange,
                LinearGradientMode.ForwardDiagonal);
            graphics.FillRectangle(brush, 0, 0, bitmap.Width, bitmap.Height);

            Random random = new(42);
            for (int i = 0; i < 400; i++)
            {
                graphics.FillEllipse(
                    Brushes.White,
                    random.Next(bitmap.Width),
                    random.Next(bitmap.Height),
                    random.Next(1, 8),
                    random.Next(1, 8));
            }
        }

        MemoryStream stream = new();
        bitmap.Save(stream, ImageFormat.Png);
        stream.Position = 0;
        return stream;
    }
}
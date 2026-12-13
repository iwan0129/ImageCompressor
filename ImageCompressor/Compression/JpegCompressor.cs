using System.Drawing.Imaging;
using System.IO;

namespace ImageCompressor.Compression;

/// <summary>
/// Compresses an image from any supported GDI+ format into a JPEG byte array.
/// </summary>
internal sealed class JpegCompressor
{
    public const int MinQuality = 1;
    public const int MaxQuality = 100;

    /// <summary>
    /// Gets or sets the JPEG encoder quality between 1 and 100. Higher values keep more detail.
    /// </summary>
    public int Quality { get; init; } = 100;

    /// <summary>
    /// Reads the image from <paramref name="imageStream"/> and writes it as JPEG.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">The quality is outside the supported range.</exception>
    /// <exception cref="InvalidOperationException">The stream is not a readable image or the JPEG codec is unavailable.</exception>
    public byte[] Compress(Stream imageStream)
    {
        if (Quality < MinQuality || Quality > MaxQuality)
        {
            throw new ArgumentOutOfRangeException(nameof(Quality), $"Quality must be between {MinQuality} and {MaxQuality}.");
        }

        System.Drawing.Bitmap bitmap;

        try
        {
            bitmap = new System.Drawing.Bitmap(imageStream);
        }
        catch (Exception exception) when (exception is ArgumentException or OutOfMemoryException)
        {
            throw new InvalidOperationException("The selected file is not a readable image.", exception);
        }

        using (bitmap)
        {
            ImageCodecInfo jpegCodec = Array.Find(
                ImageCodecInfo.GetImageEncoders(),
                codec => codec.FormatID == ImageFormat.Jpeg.Guid)
                ?? throw new InvalidOperationException("The JPEG image codec is not available on this system.");

            EncoderParameters encoderParameters = new()
            {
                Param =
                [
                    new(Encoder.Quality, Quality),
                    new(Encoder.Compression, (long)EncoderValue.CompressionLZW),
                ]
            };

            using MemoryStream output = new();
            bitmap.Save(output, jpegCodec, encoderParameters);
            return output.ToArray();
        }
    }
}
using System;
using System.Drawing;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using PixelFormat = System.Drawing.Imaging.PixelFormat;

namespace ImageCompressor.Utilities
{
    internal static class ConvertUtilities
    {
        /// <summary>
        /// Convert GDI pixel format to Media pixel format
        /// </summary>
        /// <param name="pixelFormat">GDI pixel format</param>
        /// <returns>Media pixel format</returns>
        /// <exception cref="Exception">GDI pixel format not supported</exception>
        public static System.Windows.Media.PixelFormat GetMediaPixelFormat(this PixelFormat pixelFormat)
        {
            return pixelFormat switch
            {
                PixelFormat.Format24bppRgb => PixelFormats.Bgr24,
                PixelFormat.Format32bppRgb => PixelFormats.Bgra32,
                PixelFormat.Format32bppArgb => PixelFormats.Bgra32,
                PixelFormat.Format32bppPArgb => PixelFormats.Pbgra32,
                _ => throw new Exception($"Pixel format {pixelFormat} is not supported.")
            };
        }

        /// <summary>
        /// Convert GDI Bitmap to ImageSource
        /// </summary>
        /// <param name="bmp">GDI Bitmap</param>
        /// <param name="freeze">Freeze the image source after creation.</param>
        /// <returns>ImageSource</returns>
        public static ImageSource ConvertToImageSource(this Bitmap bmp, bool freeze = false)
        {
            WriteableBitmap imgSource = new(bmp.Width, bmp.Height, 96, 96, bmp.PixelFormat.GetMediaPixelFormat(), null);

            imgSource.Lock();

            bmp.CopyPixelsTo(imgSource.BackBuffer);

            imgSource.AddDirtyRect(new(0, 0, imgSource.PixelWidth, imgSource.PixelHeight));

            imgSource.Unlock();

            if (freeze)
            {
                imgSource.Freeze();
            }

            return imgSource;
        }
    }
}

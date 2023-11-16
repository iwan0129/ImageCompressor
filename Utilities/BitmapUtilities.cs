using System;
using System.Drawing;
using System.Drawing.Imaging;

namespace ImageCompressor.Utilities
{
    internal static class BitmapUtilities
    {
        public static unsafe bool ContainsDifferentPixels(this IntPtr src, int srcHeight, int srcStride, IntPtr dest, int destHeight, int destStride)
        {
            byte* srcPixels = (byte*)src;
            byte* destPixels = (byte*)dest;
            int height = srcHeight > destHeight ? srcHeight : destHeight;
            int stride = srcStride > destStride ? srcStride : destStride;

            for (int row = 0; row < height; row++)
            {
                byte* srcCurrentRow = srcPixels + (row * srcStride);
                byte* destCurrentRow = destPixels + (row * destStride);

                for (int column = 0; column < stride; column++)
                {
                    if (srcCurrentRow[column] != destCurrentRow[column])
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public static bool ContainsDifferentPixels(this Bitmap src, Bitmap dest)
        {
            if (src == dest)
            {
                return false;
            }

            if (src == null || dest == null)
            {
                return true;
            }

            BitmapData srcData = null;
            BitmapData destData = null;

            try
            {
                srcData = src.LockBits(new Rectangle(0, 0, src.Width, src.Height), ImageLockMode.ReadOnly, src.PixelFormat);
                destData = dest.LockBits(new Rectangle(0, 0, dest.Width, dest.Height), ImageLockMode.ReadOnly, dest.PixelFormat);

                return ContainsDifferentPixels(srcData.Scan0, srcData.Height, srcData.Stride, destData.Scan0, destData.Height, destData.Stride);
            }
            finally
            {
                if (src != null && srcData != null)
                {
                    src.UnlockBits(srcData);
                }

                if (dest != null && destData != null)
                {
                    dest.UnlockBits(destData);
                }
            }
        }

        public static unsafe void CopyPixelsTo(this IntPtr src, int srcHeight, int srcStride, IntPtr dest, int destHeight, int destStride)
        {
            byte* srcPixels = (byte*)src;
            byte* destPixels = (byte*)dest;
            int height = srcHeight > destHeight ? srcHeight : destHeight;
            int stride = srcStride > destStride ? srcStride : destStride;

            for (int row = 0; row < height; row++)
            {
                byte* srcCurrentRow = srcPixels + (row * srcStride);
                byte* destCurrentRow = destPixels + (row * destStride);

                for (int column = 0; column < stride; column++)
                {
                    destCurrentRow[column] = srcCurrentRow[column];
                }
            }
        }

        public static void CopyPixelsTo(this Bitmap bmp, IntPtr dest, int destHeight, int destStride)
        {
            BitmapData bmpData = null;

            try
            {
                bmpData = bmp.LockBits(new Rectangle(0, 0, bmp.Width, bmp.Height), ImageLockMode.ReadOnly, bmp.PixelFormat);

                CopyPixelsTo(bmpData.Scan0, bmpData.Height, bmpData.Stride, dest, destHeight, destStride);
            }
            finally
            {
                if (bmp != null && bmpData != null)
                {
                    bmp.UnlockBits(bmpData);
                }
            }
        }

        public static void CopyPixelsTo(this Bitmap bmp, IntPtr dest)
        {
            BitmapData bmpData = null;

            try
            {
                bmpData = bmp.LockBits(new Rectangle(0, 0, bmp.Width, bmp.Height), ImageLockMode.ReadOnly, bmp.PixelFormat);

                CopyPixelsTo(bmpData.Scan0, bmpData.Height, bmpData.Stride, dest, bmpData.Height, bmpData.Stride);
            }
            finally
            {
                if (bmp != null && bmpData != null)
                {
                    bmp.UnlockBits(bmpData);
                }
            }
        }

        public static unsafe void CopyDifferentPixelsTo(this IntPtr src, int srcHeight, int srcStride, IntPtr dest, int destHeight, int destStride)
        {
            byte* srcPixels = (byte*)src;
            byte* destPixels = (byte*)dest;
            int height = srcHeight > destHeight ? srcHeight : destHeight;
            int stride = srcStride > destStride ? srcStride : destStride;

            for (int row = 0; row < height; row++)
            {
                byte* srcCurrentRow = srcPixels + (row * srcStride);
                byte* destCurrentRow = destPixels + (row * destStride);

                for (int column = 0; column < stride; column++)
                {
                    if (destCurrentRow[column] != srcCurrentRow[column])
                    {
                        destCurrentRow[column] = srcCurrentRow[column];
                    }
                }
            }
        }

        public static void CopyDifferentPixelsTo(this Bitmap bmp, IntPtr dest, int destHeight, int destStride)
        {
            BitmapData bmpData = null;

            try
            {
                bmpData = bmp.LockBits(new Rectangle(0, 0, bmp.Width, bmp.Height), ImageLockMode.ReadOnly, bmp.PixelFormat);

                CopyDifferentPixelsTo(bmpData.Scan0, bmpData.Height, bmpData.Stride, dest, destHeight, destStride);
            }
            finally
            {
                if (bmp != null && bmpData != null)
                {
                    bmp.UnlockBits(bmpData);
                }
            }
        }

        public static void CopyDifferentPixelsTo(this Bitmap bmp, IntPtr dest)
        {
            BitmapData bmpData = null;

            try
            {
                bmpData = bmp.LockBits(new Rectangle(0, 0, bmp.Width, bmp.Height), ImageLockMode.ReadOnly, bmp.PixelFormat);

                CopyDifferentPixelsTo(bmpData.Scan0, bmpData.Height, bmpData.Stride, dest, bmpData.Height, bmpData.Stride);
            }
            finally
            {
                if (bmp != null && bmpData != null)
                {
                    bmp.UnlockBits(bmpData);
                }
            }
        }
    }
}

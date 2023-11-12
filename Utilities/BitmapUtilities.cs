using System;
using System.Drawing;
using System.Drawing.Imaging;

namespace ImageCompressor.Utilities
{
    internal static class BitmapUtilities
    {
        public static unsafe void CopyPixelsTo(this IntPtr src, int srcHeight, int srcStride, IntPtr dest, int destHeight, int destStride)
        {
            int srcPixelLength = srcStride * srcHeight;
            int destPixelLength = destStride * destHeight;
            int srcNextModifier = 1;
            int destNextModifier = 1;

            if (srcPixelLength < 0)
            {
                srcPixelLength = -srcPixelLength;
                srcNextModifier = -srcNextModifier;
            }

            if (destPixelLength < 0)
            {
                destPixelLength = -destPixelLength;
                destNextModifier = -destNextModifier;
            }

            int remainingPixels = srcPixelLength > destPixelLength ? destPixelLength : srcPixelLength;
            int srcOffset = 0;
            int destOffset = 0;
            byte* srcPixels = (byte*)src;
            byte* destPixels = (byte*)dest;

            while (remainingPixels-- > 0)
            {
                destPixels[destOffset] = srcPixels[srcOffset];
                srcOffset += srcNextModifier;
                destOffset += destNextModifier;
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
            int srcPixelLength = srcStride * srcHeight;
            int destPixelLength = destStride * destHeight;
            int srcNextModifier = 1;
            int destNextModifier = 1;

            if (srcPixelLength < 0)
            {
                srcPixelLength = -srcPixelLength;
                srcNextModifier = -srcNextModifier;
            }

            if (destPixelLength < 0)
            {
                destPixelLength = -destPixelLength;
                destNextModifier = -destNextModifier;
            }

            int remainingPixels = srcPixelLength > destPixelLength ? destPixelLength : srcPixelLength;
            int srcOffset = 0;
            int destOffset = 0;
            byte* srcPixels = (byte*)src;
            byte* destPixels = (byte*)dest;

            while (remainingPixels-- > 0)
            {
                byte destPixel = destPixels[destOffset];
                byte srcPixel = srcPixels[srcOffset];

                if (destPixel != srcPixel)
                {
                    destPixels[destOffset] = srcPixel;
                }

                srcOffset += srcNextModifier;
                destOffset += destNextModifier;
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

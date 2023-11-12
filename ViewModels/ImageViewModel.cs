using ImageCompressor.Utilities;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Media;

namespace ImageCompressor.ViewModels
{
    internal class ImageViewModel : IDisposable, INotifyPropertyChanged
    {
        private ImageSource imageSource;

        private long quality = 100;

        private bool disposed;

        public event PropertyChangedEventHandler? PropertyChanged;

        public Bitmap GDIImage { get; private set; }

        public string FilePath { get; private set; }

        public ImageSource ImageSource
        {
            get => imageSource;

            set
            {
                imageSource = value;

                PropertyChanged?.Invoke(this, new(nameof(ImageSource)));
            }
        }

        public long Quality
        {
            get => quality;

            set
            {
                quality = value;

                PropertyChanged?.Invoke(this, new(nameof(Quality)));
            }
        }

        public ImageViewModel()
        {

        }

        ~ImageViewModel()
        {
            Dispose(disposing: false);
        }

        public bool LoadImage(string filePath)
        {
            try
            {
                GDIImage?.Dispose();

                using FileStream fstream = new(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);

                GDIImage = new Bitmap(fstream);

                ImageSource = GDIImage.ConvertToImageSource();

                FilePath = filePath;

                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool SaveImage(string filePath)
        {
            if (GDIImage == null)
            {
                return false;
            }

            try
            {
                ImageCodecInfo imageCodecInfo = Array.Find(ImageCodecInfo.GetImageEncoders(), imageCodecInfo => imageCodecInfo.FormatID == ImageFormat.Jpeg.Guid) ?? throw new InvalidOperationException($"Unable to find jpeg image codec");
                EncoderParameters encoderParameters = new()
                {
                    Param = new EncoderParameter[]
                    {
                        new(Encoder.Quality, Quality),
                        new(Encoder.Compression, (long)EncoderValue.CompressionLZW),
                    }
                };

                GDIImage.Save(filePath, imageCodecInfo, encoderParameters);

                return true;
            }
            catch
            {
                return false;
            }
        }

        public string GetFileExtensionType()
        {
            ImageCodecInfo imageCodecInfo = Array.Find(ImageCodecInfo.GetImageEncoders(), imageCodecInfo => imageCodecInfo.FormatID == GDIImage.RawFormat.Guid);

            return imageCodecInfo?.FormatDescription?.ToLower();
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposed)
            {
                disposed = true;

                PropertyChanged = null;

                if (disposing)
                {
                    GDIImage?.Dispose();
                }

                GDIImage = null;

                ImageSource = null;

                FilePath = null;
            }
        }

        public void Dispose()
        {
            Dispose(disposing: true);

            GC.SuppressFinalize(this);
        }
    }
}

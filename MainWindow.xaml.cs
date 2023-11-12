using Microsoft.Win32;
using System.Windows;

namespace ImageCompressor
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void SelectImageButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new();

            if (openFileDialog.ShowDialog() == true && !ImageViewModel.LoadImage(openFileDialog.FileName))
            {
                MessageBox.Show("The selected file is not an image. Please select file that is an image", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CompressButton_Click(object sender, RoutedEventArgs e)
        {
            if (ImageViewModel.GDIImage != null)
            {
                SaveFileDialog saveFileDialog = new()
                {
                    Filter = $"jpg|*.jpg",
                    DefaultExt = "jpg"
                };

                if (saveFileDialog.ShowDialog() == true)
                {
                    ImageViewModel.SaveImage(saveFileDialog.FileName);
                }
            }
        }
    }
}

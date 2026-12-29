using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices.WindowsRuntime;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Imaging;
using PuzzleGenerator.ViewModels;
using Windows.Storage.Streams;

namespace PuzzleGenerator.Views
{
    /// <summary>
    /// The Image Editor page shown inside the main page's content frame.
    /// </summary>
    public sealed partial class ImageEditorPage : Page, ITitledPage
    {
        public ImageEditorPageViewModel ViewModel { get; }

        public string Title => ViewModel.Title;

        public ImageEditorPage()
        {
            ViewModel = new ImageEditorPageViewModel();
            ViewModel.PropertyChanged += ViewModel_PropertyChanged;
            InitializeComponent();
        }

        private async void ResizeButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            ResizeWidthBox.Value = ViewModel.ImageWidth;
            ResizeHeightBox.Value = ViewModel.ImageHeight;
            if (await ResizeDialog.ShowAsync() != ContentDialogResult.Primary)
            {
                return;
            }
            if (double.IsNaN(ResizeWidthBox.Value) || double.IsNaN(ResizeHeightBox.Value))
            {
                ViewModel.ErrorMessage = "Enter a width and height in pixels.";
                return;
            }
            ViewModel.ResizeImage((int)ResizeWidthBox.Value, (int)ResizeHeightBox.Value);
        }

        private void LoadedImage_Tapped(object sender, Microsoft.UI.Xaml.Input.TappedRoutedEventArgs e)
        {
            if (!ViewModel.IsFillMode)
            {
                return;
            }
            var point = e.GetPosition(LoadedImage);
            ViewModel.FillAt((int)point.X, (int)point.Y);
        }

        private async void ViewModel_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName != nameof(ViewModel.ImageData))
            {
                return;
            }
            if (ViewModel.ImageData is not { Length: > 0 } data)
            {
                LoadedImage.Source = null;
                ImageCanvas.Width = ImageCanvas.Height = 0;
                return;
            }
            try
            {
                var bitmap = new BitmapImage();
                using var stream = new InMemoryRandomAccessStream();
                await stream.WriteAsync(data.AsBuffer());
                stream.Seek(0);
                await bitmap.SetSourceAsync(stream);
                LoadedImage.Source = bitmap;
                ImageCanvas.Width = bitmap.PixelWidth;
                ImageCanvas.Height = bitmap.PixelHeight;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                ViewModel.ErrorMessage = $"Could not display the image: {ex.Message}";
            }
        }
    }
}

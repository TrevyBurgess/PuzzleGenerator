using System.ComponentModel;
using System.Diagnostics;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml.Controls;
using PuzzleGenerator.ViewModels;

namespace PuzzleGenerator.Views
{
    /// <summary>
    /// The RTF to PNG page shown inside the main page's content frame.
    /// </summary>
    public sealed partial class RtfToPngPage : Page, ITitledPage
    {
        public RtfToPngPageViewModel ViewModel { get; }

        public string Title => ViewModel.Title;

        public RtfToPngPage()
        {
            ViewModel = new RtfToPngPageViewModel();
            ViewModel.PropertyChanged += ViewModel_PropertyChanged;
            InitializeComponent();
        }

        private void ViewModel_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName != nameof(ViewModel.RtfText))
            {
                return;
            }
            try
            {
                RtfView.Document.SetText(TextSetOptions.FormatRtf, ViewModel.RtfText);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                RtfView.Document.SetText(TextSetOptions.None, ViewModel.RtfText);
            }
        }
    }
}

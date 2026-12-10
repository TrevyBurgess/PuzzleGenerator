using Microsoft.UI.Xaml;

namespace GuiTestApp
{
    /// <summary>
    /// The window that hosts pages under test. GUI tests replace its
    /// <see cref="Window.Content"/> with the page being exercised.
    /// </summary>
    public sealed partial class GuiTestAppWindow : Window
    {
        public GuiTestAppWindow()
        {
            InitializeComponent();
        }
    }
}

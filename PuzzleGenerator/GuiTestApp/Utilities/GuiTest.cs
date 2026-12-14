using Microsoft.UI.Xaml;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GuiTestApp.Utilities
{
    /// <summary>
    /// Shared plumbing for GUI tests: host a page in <see cref="GuiTestApp.TestWindow"/>,
    /// let queued UI work complete, then inspect the live visual tree.
    /// </summary>
    internal static class GuiTest
    {
        /// <summary>
        /// Creates the page, makes it the test window's content, and waits for
        /// Loaded/navigation work to flush through the dispatcher.
        /// </summary>
        public static async Task<TPage> LoadPageAsync<TPage>() where TPage : UIElement, new()
        {
            var page = new TPage();
            GuiTestApp.TestWindow.Content = page;
            await FlushAsync();
            await FlushAsync();
            return page;
        }

        /// <summary>
        /// Finds a named descendant element, failing the test if it isn't present.
        /// </summary>
        public static T Find<T>(DependencyObject root, string name) where T : FrameworkElement
        {
            var element = VisualTreeSearch.FindDescendant<T>(root, name);
            Assert.IsNotNull(element, $"Element '{name}' was not found in the visual tree.");
            return element!;
        }

        /// <summary>Yields until dispatcher work queued ahead of this call completes.</summary>
        public static Task FlushAsync() => GuiTestApp.TestWindow.DispatcherQueue.FlushAsync();
    }
}

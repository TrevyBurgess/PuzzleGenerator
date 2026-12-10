using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;

namespace GuiTestApp.Utilities
{
    /// <summary>
    /// Walks the live visual tree to find elements created by the pages under test.
    /// </summary>
    public static class VisualTreeSearch
    {
        /// <summary>
        /// Finds the first descendant element of type <typeparamref name="T"/> with the
        /// given <see cref="FrameworkElement.Name"/>, or <see langword="null"/>.
        /// </summary>
        public static T? FindDescendant<T>(DependencyObject? root, string name) where T : FrameworkElement
        {
            if (root is null)
            {
                return null;
            }
            int childCount = VisualTreeHelper.GetChildrenCount(root);
            for (int i = 0; i < childCount; i++)
            {
                var child = VisualTreeHelper.GetChild(root, i);
                if (child is T element && element.Name == name)
                {
                    return element;
                }
                var found = FindDescendant<T>(child, name);
                if (found is not null)
                {
                    return found;
                }
            }
            return null;
        }
    }
}

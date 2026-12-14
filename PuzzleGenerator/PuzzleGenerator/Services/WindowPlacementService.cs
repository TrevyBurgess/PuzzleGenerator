using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Windows.Graphics;

namespace PuzzleGenerator.Services
{
    /// <summary>
    /// Persists the main window's position and size in
    /// <see cref="Windows.Storage.ApplicationDataContainer.Values"/>-style settings
    /// and restores them on the next launch.
    /// </summary>
    public static class WindowPlacementService
    {
        private const string PositionXKey = "WindowPositionX";
        private const string PositionYKey = "WindowPositionY";
        private const string WidthKey = "WindowWidth";
        private const string HeightKey = "WindowHeight";
        private const int MinimumSize = 100;

        /// <summary>Writes the window's current position and size to <paramref name="settings"/>.</summary>
        public static void Save(Window window, IDictionary<string, object> settings)
        {
            var appWindow = window.AppWindow;
            Write(settings, appWindow.Position.X, appWindow.Position.Y, appWindow.Size.Width, appWindow.Size.Height);
        }

        /// <summary>
        /// Restores the window's saved position and size. Skips the restore when no
        /// placement was saved or the saved position is off every display.
        /// </summary>
        public static bool TryRestore(Window window, IDictionary<string, object> settings)
        {
            if (!TryRead(settings, out int x, out int y, out int width, out int height))
            {
                return false;
            }
            if (DisplayArea.GetFromPoint(new PointInt32(x, y), DisplayAreaFallback.None) is null)
            {
                return false;
            }
            var appWindow = window.AppWindow;
            appWindow.Move(new PointInt32(x, y));
            appWindow.Resize(new SizeInt32(Math.Max(MinimumSize, width), Math.Max(MinimumSize, height)));
            return true;
        }

        public static void Write(IDictionary<string, object> settings, int x, int y, int width, int height)
        {
            settings[PositionXKey] = x;
            settings[PositionYKey] = y;
            settings[WidthKey] = width;
            settings[HeightKey] = height;
        }

        public static bool TryRead(
            IDictionary<string, object> settings,
            out int x,
            out int y,
            out int width,
            out int height)
        {
            x = y = width = height = 0;
            if (!settings.TryGetValue(PositionXKey, out var xv) || xv is not int xi
                || !settings.TryGetValue(PositionYKey, out var yv) || yv is not int yi
                || !settings.TryGetValue(WidthKey, out var wv) || wv is not int wi
                || !settings.TryGetValue(HeightKey, out var hv) || hv is not int hi)
            {
                return false;
            }
            (x, y, width, height) = (xi, yi, wi, hi);
            return true;
        }
    }
}

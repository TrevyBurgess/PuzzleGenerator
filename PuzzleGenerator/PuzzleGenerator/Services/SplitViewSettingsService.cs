namespace PuzzleGenerator.Services
{
    /// <summary>
    /// Persists the main page's SplitView pane state — open/closed and the open
    /// width — in <see cref="Windows.Storage.ApplicationDataContainer.Values"/>-style
    /// settings so it survives between app launches.
    /// </summary>
    public static class SplitViewSettingsService
    {
        private const string IsPaneOpenKey = "SplitViewIsPaneOpen";
        private const string OpenPaneLengthKey = "SplitViewOpenPaneLength";

        public static void Write(IDictionary<string, object> settings, bool isPaneOpen, double openPaneLength)
        {
            settings[IsPaneOpenKey] = isPaneOpen;
            settings[OpenPaneLengthKey] = openPaneLength;
        }

        public static bool TryRead(
            IDictionary<string, object> settings,
            out bool isPaneOpen,
            out double openPaneLength)
        {
            isPaneOpen = false;
            openPaneLength = 0;
            if (!settings.TryGetValue(IsPaneOpenKey, out var ov) || ov is not bool oi
                || !settings.TryGetValue(OpenPaneLengthKey, out var lv) || lv is not double li)
            {
                return false;
            }
            (isPaneOpen, openPaneLength) = (oi, li);
            return true;
        }
    }
}

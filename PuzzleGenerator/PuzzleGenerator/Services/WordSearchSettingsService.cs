namespace PuzzleGenerator.Services
{
    /// <summary>
    /// Persists the Word Search page's grid dimensions in
    /// <see cref="Windows.Storage.ApplicationDataContainer.Values"/>-style settings
    /// so they survive between page navigations and app launches.
    /// </summary>
    public static class WordSearchSettingsService
    {
        private const string RowsKey = "WordSearchRows";
        private const string ColumnsKey = "WordSearchColumns";

        public static void Write(IDictionary<string, object> settings, int rows, int columns)
        {
            settings[RowsKey] = rows;
            settings[ColumnsKey] = columns;
        }

        public static bool TryRead(IDictionary<string, object> settings, out int rows, out int columns)
        {
            rows = columns = 0;
            if (!settings.TryGetValue(RowsKey, out var rv) || rv is not int ri
                || !settings.TryGetValue(ColumnsKey, out var cv) || cv is not int ci)
            {
                return false;
            }
            (rows, columns) = (ri, ci);
            return true;
        }
    }
}

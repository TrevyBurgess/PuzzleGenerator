namespace PuzzleGenerator.Services
{
    /// <summary>
    /// Persists the Soduko page's selected difficulty in
    /// <see cref="Windows.Storage.ApplicationDataContainer.Values"/>-style
    /// settings so it survives between app launches.
    /// </summary>
    public static class SodukoSettingsService
    {
        private const string DifficultyKey = "SodukoDifficulty";

        public static void Write(IDictionary<string, object> settings, int difficultyIndex)
        {
            settings[DifficultyKey] = difficultyIndex;
        }

        public static bool TryRead(IDictionary<string, object> settings, out int difficultyIndex)
        {
            difficultyIndex = 0;
            if (!settings.TryGetValue(DifficultyKey, out var value) || value is not int index)
            {
                return false;
            }
            difficultyIndex = index;
            return true;
        }
    }
}

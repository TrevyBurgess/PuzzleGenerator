namespace PuzzleGenerator.Services
{
    /// <summary>
    /// Shows file pickers to load text from or save text to a chosen file.
    /// </summary>
    public interface ITextFilePicker
    {
        /// <summary>Returns the chosen file's text, or null when cancelled.</summary>
        Task<string?> PickTextFileAsync();

        /// <summary>Saves <paramref name="text"/> to the chosen file; returns false when cancelled.</summary>
        Task<bool> SaveTextFileAsync(string text);
    }
}

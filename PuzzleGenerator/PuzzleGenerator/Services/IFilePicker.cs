namespace PuzzleGenerator.Services
{
    /// <summary>
    /// Shows file pickers to load text from, or save bytes/text to, a chosen file.
    /// </summary>
    public interface IFilePicker
    {
        /// <summary>Returns the chosen file's text, or null when cancelled.</summary>
        Task<string?> PickTextFileAsync();

        /// <summary>Returns the chosen RTF file's name and text, or null when cancelled.</summary>
        Task<(string Name, string Text)?> PickRtfFileAsync();

        /// <summary>Saves <paramref name="text"/> to the chosen file; returns false when cancelled.</summary>
        Task<bool> SaveTextFileAsync(string text);

        /// <summary>Saves <paramref name="pngData"/> to the chosen file; returns false when cancelled.</summary>
        Task<bool> SavePngFileAsync(byte[] pngData);
    }
}

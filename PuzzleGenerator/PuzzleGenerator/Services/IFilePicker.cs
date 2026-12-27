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

        /// <summary>Returns the chosen image file's name and bytes, or null when cancelled.</summary>
        Task<(string Name, byte[] Data)?> PickImageFileAsync();

        /// <summary>
        /// Saves <paramref name="imageData"/> to the chosen file; returns false when cancelled.
        /// <paramref name="extension"/> is the offered file type (e.g. ".png") and
        /// <paramref name="suggestedName"/> the initial file name.
        /// </summary>
        Task<bool> SaveImageFileAsync(byte[] imageData, string suggestedName, string extension);

        /// <summary>Saves <paramref name="text"/> to the chosen file; returns false when cancelled.</summary>
        Task<bool> SaveTextFileAsync(string text);

        /// <summary>Saves <paramref name="pngData"/> to the chosen file; returns false when cancelled.</summary>
        Task<bool> SavePngFileAsync(byte[] pngData);
    }
}

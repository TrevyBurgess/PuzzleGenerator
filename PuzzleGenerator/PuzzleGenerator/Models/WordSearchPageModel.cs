namespace PuzzleGenerator.Models
{
    /// <summary>
    /// Defaults and data for the Word Search page.
    /// </summary>
    public class WordSearchPageModel
    {
        public string Title { get; } = "Word Search";

        public double MinimumGridSize { get; } = 5;

        public double MaximumGridSize { get; } = 30;

        public int DefaultRows { get; } = 12;

        public int DefaultColumns { get; } = 12;

        public int WordsPerColumn { get; } = 10;

        public string WordsText { get; } =
            "PUZZLE\nGENERATOR\nWORD\nSEARCH\nGRID\nLETTER\nHIDDEN\nSOLVE";
    }
}

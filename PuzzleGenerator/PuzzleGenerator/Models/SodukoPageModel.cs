namespace PuzzleGenerator.Models
{
    /// <summary>
    /// Defaults and data for the Soduko page.
    /// </summary>
    public class SodukoPageModel
    {
        public string Title { get; } = "Soduko";

        /// <summary>Difficulty choices in <see cref="Services.SudokuDifficulty"/> order.</summary>
        public IReadOnlyList<string> Difficulties { get; } = (string[])["Easy", "Medium", "Hard"];

        public int DefaultDifficultyIndex { get; } = 1;
    }
}

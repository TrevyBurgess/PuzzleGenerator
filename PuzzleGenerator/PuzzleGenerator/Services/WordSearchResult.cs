namespace PuzzleGenerator.Services
{
    /// <summary>
    /// A generated word-search puzzle: the letter grid plus the words placed in it,
    /// sorted alphabetically.
    /// </summary>
    public record WordSearchResult(char[,] Grid, IReadOnlyList<string> Words)
    {
        /// <summary>
        /// Words from the input list that could not be placed in the grid,
        /// sorted alphabetically.
        /// </summary>
        public IReadOnlyList<string> UnplacedWords { get; init; } = [];
    }
}

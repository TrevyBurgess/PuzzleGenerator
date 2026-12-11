namespace PuzzleGenerator.Services
{
    /// <summary>
    /// A generated word-search puzzle: the letter grid plus the words placed in it,
    /// sorted alphabetically.
    /// </summary>
    public record WordSearchResult(char[,] Grid, IReadOnlyList<string> Words);
}

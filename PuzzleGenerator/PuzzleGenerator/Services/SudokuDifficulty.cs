namespace PuzzleGenerator.Services
{
    /// <summary>
    /// How many given digits a generated Sudoku puzzle starts with — fewer
    /// givens means a harder puzzle.
    /// </summary>
    public enum SudokuDifficulty
    {
        Easy,
        Medium,
        Hard,
    }
}

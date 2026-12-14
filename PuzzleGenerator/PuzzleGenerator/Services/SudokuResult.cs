namespace PuzzleGenerator.Services
{
    /// <summary>
    /// A generated Sudoku puzzle: the 9x9 grid with 0 marking empty cells, plus
    /// the completed solution grid.
    /// </summary>
    public record SudokuResult(int[,] Puzzle, int[,] Solution);
}

namespace PuzzleGenerator.Views
{
    /// <summary>
    /// Implemented by content pages so the shell can title the window.
    /// </summary>
    public interface ITitledPage
    {
        /// <summary>The display name of the page, e.g. "Home".</summary>
        string Title { get; }
    }
}

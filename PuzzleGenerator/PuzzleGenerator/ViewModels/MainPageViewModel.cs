using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace PuzzleGenerator.ViewModels
{
    /// <summary>
    /// Sample ViewModel using CommunityToolkit.Mvvm partial property syntax.
    /// Uses <see cref="ObservableProperty"/> for change notification and
    /// <see cref="RelayCommand"/> for command binding.
    /// </summary>
    public partial class MainPageViewModel : ObservableObject
    {
        [ObservableProperty]
        public partial int Counter { get; set; }

        public const double MinPaneWidth = 160;
        public const double MaxPaneWidth = 400;

        [ObservableProperty]
        public partial bool IsPaneOpen { get; set; }

        [ObservableProperty]
        public partial double OpenPaneLength { get; set; } = 200;

        /// <summary>
        /// Adjusts the SplitView pane width by <paramref name="delta"/> pixels,
        /// clamped to <see cref="MinPaneWidth"/>–<see cref="MaxPaneWidth"/>.
        /// </summary>
        public void ResizePane(double delta)
        {
            OpenPaneLength = Math.Clamp(OpenPaneLength + delta, MinPaneWidth, MaxPaneWidth);
        }

        [RelayCommand]
        private void TogglePane()
        {
            IsPaneOpen = !IsPaneOpen;
        }

        [RelayCommand]
        private void Increment()
        {
            Counter++;
        }

        [RelayCommand]
        private void Decrement()
        {
            Counter--;
        }
    }
}

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PuzzleGenerator.Services;

namespace PuzzleGenerator.ViewModels
{
    /// <summary>
    /// Sample ViewModel using CommunityToolkit.Mvvm partial property syntax.
    /// Uses <see cref="ObservableProperty"/> for change notification and
    /// <see cref="RelayCommand"/> for command binding.
    /// </summary>
    public partial class MainPageViewModel : ObservableObject
    {
        private readonly IDictionary<string, object>? _settings;

        public MainPageViewModel(IDictionary<string, object>? settings = null)
        {
            _settings = settings;
            if (settings is not null
                && SplitViewSettingsService.TryRead(settings, out bool isPaneOpen, out double openPaneLength))
            {
                IsPaneOpen = isPaneOpen;
                OpenPaneLength = Math.Clamp(openPaneLength, MinPaneWidth, MaxPaneWidth);
            }
        }

        [ObservableProperty]
        public partial int Counter { get; set; }

        public const double MinPaneWidth = 160;
        public const double MaxPaneWidth = 400;

        [ObservableProperty]
        public partial bool IsPaneOpen { get; set; }

        [ObservableProperty]
        public partial double OpenPaneLength { get; set; } = 200;

        partial void OnIsPaneOpenChanged(bool value) => SavePaneState();

        partial void OnOpenPaneLengthChanged(double value) => SavePaneState();

        private void SavePaneState()
        {
            if (_settings is not null)
            {
                SplitViewSettingsService.Write(_settings, IsPaneOpen, OpenPaneLength);
            }
        }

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

using System.Diagnostics;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Dispatching;

namespace ChronoLab;

public partial class MainPage : ContentPage
{
    private readonly Stopwatch _stopwatch = new();
    private readonly IDispatcherTimer _displayTimer;

    public MainPage()
    {
        InitializeComponent();

        _displayTimer = Dispatcher.CreateTimer();
        _displayTimer.Interval = TimeSpan.FromMilliseconds(25);
        _displayTimer.IsRepeating = true;
        _displayTimer.Tick += (_, _) =>
        {
            StopwatchDisplay.Elapsed = _stopwatch.Elapsed;
        };
        _displayTimer.Start();

        StopwatchDisplay.Elapsed = TimeSpan.Zero;
    }

    private void StartButton_Clicked(object sender, EventArgs e)
    {
        if (!_stopwatch.IsRunning)
        {
            _stopwatch.Start();
        }
    }

    private void PauseButton_Clicked(object sender, EventArgs e)
    {
        _stopwatch.Stop();
        StopwatchDisplay.Elapsed = _stopwatch.Elapsed;
    }

    private void ResetButton_Clicked(object sender, EventArgs e)
    {
        _stopwatch.Reset();
        StopwatchDisplay.Elapsed = TimeSpan.Zero;
    }
}

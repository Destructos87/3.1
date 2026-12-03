using System;
using Avalonia.Controls;
using Avalonia.Threading;

namespace minutnik;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _timer;
    private TimeSpan _remaining;
    private DateTime _phaseEndsAt;
    private bool _isWorkPhase = true;
    private bool _isRunning;
    private int _completedCycles;

    public MainWindow()
    {
        InitializeComponent();

        _remaining = GetWorkDuration();
        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(200)
        };
        _timer.Tick += Timer_Tick;
        WorkDuration.ValueChanged += (_, _) => DurationChanged(isWorkPhase: true);
        BreakDuration.ValueChanged += (_, _) => DurationChanged(isWorkPhase: false);
        Render();
    }

    private void StartPause_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (_isRunning)
        {
            UpdateTimer(DateTime.UtcNow);
            _timer.Stop();
            _isRunning = false;
        }
        else
        {
            if (_remaining <= TimeSpan.Zero)
            {
                _remaining = GetCurrentPhaseDuration();
            }

            _phaseEndsAt = DateTime.UtcNow + _remaining;
            _isRunning = true;
            _timer.Start();
        }

        Render();
    }

    private void Reset_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        _timer.Stop();
        _isRunning = false;
        _isWorkPhase = true;
        _completedCycles = 0;
        _remaining = GetWorkDuration();
        Render();
    }

    private void Timer_Tick(object? sender, EventArgs e)
    {
        UpdateTimer(DateTime.UtcNow);
        Render();
    }

    private void UpdateTimer(DateTime now)
    {
        while (_phaseEndsAt <= now)
        {
            if (_isWorkPhase)
            {
                _completedCycles++;
                _isWorkPhase = false;
            }
            else
            {
                _isWorkPhase = true;
            }

            _phaseEndsAt += GetCurrentPhaseDuration();
        }

        _remaining = _phaseEndsAt - now;
    }

    private void DurationChanged(bool isWorkPhase)
    {
        if (!_isRunning && _isWorkPhase == isWorkPhase)
        {
            _remaining = GetCurrentPhaseDuration();
            Render();
        }
    }

    private TimeSpan GetCurrentPhaseDuration()
    {
        return _isWorkPhase ? GetWorkDuration() : GetBreakDuration();
    }

    private TimeSpan GetWorkDuration()
    {
        return TimeSpan.FromMinutes((double)(WorkDuration.Value ?? 25m));
    }

    private TimeSpan GetBreakDuration()
    {
        return TimeSpan.FromMinutes((double)(BreakDuration.Value ?? 5m));
    }

    private void Render()
    {
        var totalSeconds = Math.Max(0, (int)Math.Ceiling(_remaining.TotalSeconds));
        TimeText.Text = $"{totalSeconds / 60:00}:{totalSeconds % 60:00}";
        PhaseText.Text = _isWorkPhase ? "Praca" : "Przerwa";
        CycleCountText.Text = _completedCycles.ToString();
        StartPauseButton.Content = _isRunning ? "Pauza" : "Start";
    }
}
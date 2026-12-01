using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace minutnik;

public partial class MainWindow : Window
{
    private const int DefaultWorkMinutes = 25;
    private const int DefaultBreakMinutes = 5;

    private readonly DispatcherTimer _timer;
    private int _remainingSeconds;
    private bool _isRunning;
    private bool _isWorkPhase = true;
    private int _cycles;

    public MainWindow()
    {
        InitializeComponent();

        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };
        _timer.Tick += OnTimerTick;

        ResetTimerState();
    }

    private void OnTimerTick(object? sender, EventArgs e)
    {
        if (_remainingSeconds > 0)
        {
            _remainingSeconds--;
            UpdateDisplay();
        }

        if (_remainingSeconds == 0)
        {
            HandlePhaseCompleted();
        }
    }

    private void HandlePhaseCompleted()
    {
        if (_isWorkPhase)
        {
            _cycles++;
            _isWorkPhase = false;
            _remainingSeconds = GetDurationMinutes(BreakDurationTextBox, DefaultBreakMinutes) * 60;
            UpdateDisplay();
            // Break starts automatically when work finishes.
            return;
        }

        _timer.Stop();
        _isRunning = false;
        _isWorkPhase = true;
        _remainingSeconds = GetDurationMinutes(WorkDurationTextBox, DefaultWorkMinutes) * 60;
        StartPauseButton.Content = "Start";
        UpdateDisplay();
    }

    private void OnStartPauseClick(object? sender, RoutedEventArgs e)
    {
        if (_isRunning)
        {
            _timer.Stop();
            _isRunning = false;
            StartPauseButton.Content = "Start";
            return;
        }

        if (_remainingSeconds <= 0)
        {
            _remainingSeconds = GetCurrentPhaseSeconds();
            UpdateDisplay();
        }

        _isRunning = true;
        StartPauseButton.Content = "Pauza";
        _timer.Start();
    }

    private void OnResetClick(object? sender, RoutedEventArgs e)
    {
        ResetTimerState();
    }

    private void OnDurationTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (_isRunning || PhaseTextBlock is null || TimerTextBlock is null || CyclesTextBlock is null)
        {
            return;
        }

        _remainingSeconds = GetCurrentPhaseSeconds();
        UpdateDisplay();
    }

    private void ResetTimerState()
    {
        _timer.Stop();
        _isRunning = false;
        _isWorkPhase = true;
        _remainingSeconds = GetDurationMinutes(WorkDurationTextBox, DefaultWorkMinutes) * 60;
        StartPauseButton.Content = "Start";
        UpdateDisplay();
    }

    private int GetCurrentPhaseSeconds()
    {
        int minutes = _isWorkPhase
            ? GetDurationMinutes(WorkDurationTextBox, DefaultWorkMinutes)
            : GetDurationMinutes(BreakDurationTextBox, DefaultBreakMinutes);
        return minutes * 60;
    }

    private static int GetDurationMinutes(TextBox input, int fallbackMinutes)
    {
        if (int.TryParse(input.Text, out int minutes) && minutes > 0)
        {
            return minutes;
        }

        return fallbackMinutes;
    }

    private void UpdateDisplay()
    {
        int minutes = _remainingSeconds / 60;
        int seconds = _remainingSeconds % 60;

        PhaseTextBlock.Text = _isWorkPhase ? "Praca" : "Przerwa";
        TimerTextBlock.Text = $"{minutes:D2}:{seconds:D2}";
        CyclesTextBlock.Text = $"Skończone cykle: {_cycles}";
    }
}

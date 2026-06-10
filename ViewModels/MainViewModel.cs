using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GongSolutions.Wpf.DragDrop;
using Microsoft.Win32;
using StudyTimerApp.Models;
using StudyTimerApp.Services;
using Drawing = System.Drawing;
using Forms = System.Windows.Forms;

namespace StudyTimerApp.ViewModels;

public partial class MainViewModel : ObservableObject, GongSolutions.Wpf.DragDrop.IDropTarget
{
    private readonly ITimerService _timerService;
    private readonly IThemeService _themeService;
    private readonly IPersistenceService _persistenceService;
    private readonly INotificationService _notificationService;

    [ObservableProperty]
    private string _remainingTimeDisplay = "00:00";

    [ObservableProperty]
    private TimerTask? _currentTask;

    [ObservableProperty]
    private TimerState _timerState;

    [ObservableProperty]
    private string _statusDisplay = "STOPPED";

    [ObservableProperty]
    private string _newTaskTitle = string.Empty;

    [ObservableProperty]
    private string _newTaskTimeInput = "00:25:00";

    [ObservableProperty]
    private string _newTaskNotificationText = string.Empty;

    [ObservableProperty]
    private string _themeName = "Default";

    [ObservableProperty]
    private string _backgroundColor = "#FFFFFF";

    [ObservableProperty]
    private string _primaryColor = "#0078D7";

    [ObservableProperty]
    private string _secondaryColor = "#F3F3F3";

    [ObservableProperty]
    private string _textColor = "#000000";

    [ObservableProperty]
    private string _cursorPath = string.Empty;

    [ObservableProperty]
    private string _backgroundImagePath = string.Empty;

    [ObservableProperty]
    private double _backgroundImageOpacity = 0.2;

    [ObservableProperty]
    private string _notificationSoundPath = string.Empty;

    [ObservableProperty]
    private string _notificationAnimation = "Fade";

    [ObservableProperty]
    private TimerTask? _editingPreset;

    [ObservableProperty]
    private string _presetEditStatus = "Add to Presets";

    public ObservableCollection<TimerTask> Queue { get; } = new();
    public ObservableCollection<TimerTask> History { get; } = new();
    public ObservableCollection<FloatingIcon> FloatingIcons { get; } = new();
    public IReadOnlyList<string> NotificationAnimationOptions { get; } = new[] { "Fade", "Slide" };

    public MainViewModel(
        ITimerService timerService, 
        IThemeService themeService, 
        IPersistenceService persistenceService,
        INotificationService notificationService)
    {
        _timerService = timerService;
        _themeService = themeService;
        _persistenceService = persistenceService;
        _notificationService = notificationService;

        _timerService.Tick += TimerService_Tick;
        _timerService.TaskCompleted += TimerService_TaskCompleted;
        _timerService.QueueCompleted += TimerService_QueueCompleted;

        LoadThemeSettings();
        LoadFloatingIcons();
        LoadHistory();
        LoadDefaultPresets();

        UpdateState();
    }

    private void TimerService_Tick(object? sender, TimeSpan remainingTime)
    {
        if (remainingTime.TotalHours >= 1)
        {
            RemainingTimeDisplay = remainingTime.ToString(@"hh\:mm\:ss");
        }
        else
        {
            RemainingTimeDisplay = remainingTime.ToString(@"mm\:ss");
        }
    }

    private void TimerService_TaskCompleted(object? sender, TimerTask task)
    {
        AddToHistory(task);
        _notificationService.ShowNotification(task);
        UpdateState();
    }

    private void TimerService_QueueCompleted(object? sender, EventArgs e)
    {
        UpdateState();
        RemainingTimeDisplay = "00:00";
    }

    private void UpdateState()
    {
        TimerState = _timerService.State;
        CurrentTask = _timerService.CurrentTask;
        StatusDisplay = TimerState.ToString().ToUpper();
        
        // Refresh Queue
        Queue.Clear();
        foreach (var task in _timerService.Queue)
        {
            Queue.Add(task);
        }
    }

    [RelayCommand]
    private void Start()
    {
        _timerService.Start();
        UpdateState();
    }

    [RelayCommand]
    private void Pause()
    {
        _timerService.Pause();
        UpdateState();
    }

    [RelayCommand]
    private void Stop()
    {
        _timerService.Stop();
        UpdateState();
        RemainingTimeDisplay = "00:00";
    }

    [RelayCommand]
    private void Reset()
    {
        _timerService.Reset();
    }

    [RelayCommand]
    private void AddCustomTask()
    {
        if (string.IsNullOrWhiteSpace(NewTaskTitle)) return;
        if (!TryParseTimeInput(NewTaskTimeInput, out TimeSpan duration)) return;

        var task = new TimerTask(NewTaskTitle, duration, NewTaskNotificationText);
        _timerService.AddToQueue(task);
        
        NewTaskTitle = string.Empty;
        NewTaskNotificationText = string.Empty;
        UpdateState();
    }

    [RelayCommand]
    private void AddToPresets()
    {
        if (string.IsNullOrWhiteSpace(NewTaskTitle)) return;
        if (!TryParseTimeInput(NewTaskTimeInput, out TimeSpan duration)) return;

        var task = new TimerTask(NewTaskTitle, duration, NewTaskNotificationText);
        SavePreset(task);
        ClearPresetEditor();
    }

    private bool TryParseTimeInput(string input, out TimeSpan duration)
    {
        duration = TimeSpan.Zero;
        if (string.IsNullOrWhiteSpace(input)) return false;

        // Try standard formats: HH:mm:ss, mm:ss, ss
        string[] parts = input.Split(':').Reverse().ToArray();
        
        try
        {
            double seconds = 0;
            double minutes = 0;
            double hours = 0;

            if (parts.Length > 0) seconds = double.Parse(parts[0], CultureInfo.InvariantCulture);
            if (parts.Length > 1) minutes = double.Parse(parts[1], CultureInfo.InvariantCulture);
            if (parts.Length > 2) hours = double.Parse(parts[2], CultureInfo.InvariantCulture);

            duration = TimeSpan.FromHours(hours) + TimeSpan.FromMinutes(minutes) + TimeSpan.FromSeconds(seconds);
            return duration.TotalSeconds > 0;
        }
        catch
        {
            return false;
        }
    }

    [RelayCommand]
    private void RemoveFromQueue(TimerTask task)
    {
        _timerService.RemoveFromQueue(task);
        UpdateState();
    }

    [RelayCommand]
    private void MoveUp(TimerTask task)
    {
        int index = Queue.IndexOf(task);
        if (index > 0)
        {
            _timerService.MoveTask(index, index - 1);
            UpdateState();
        }
    }

    [RelayCommand]
    private void MoveDown(TimerTask task)
    {
        int index = Queue.IndexOf(task);
        if (index >= 0 && index < Queue.Count - 1)
        {
            _timerService.MoveTask(index, index + 1);
            UpdateState();
        }
    }

    [RelayCommand]
    private void SelectPreset(TimerTask task)
    {
        _timerService.AddToQueue(new TimerTask(task.Title, task.Duration, task.NotificationText));
        UpdateState();
    }

    [RelayCommand]
    private void EditPreset(TimerTask task)
    {
        EditingPreset = task;
        PresetEditStatus = "Save Preset";
        NewTaskTitle = task.Title;
        NewTaskTimeInput = FormatDuration(task.Duration);
        NewTaskNotificationText = task.NotificationText;
    }

    [RelayCommand]
    private void DeletePreset(TimerTask task)
    {
        History.Remove(task);
        if (ReferenceEquals(EditingPreset, task))
        {
            ClearPresetEditor();
        }

        SaveHistory();
    }

    [RelayCommand]
    private void CancelPresetEdit()
    {
        ClearPresetEditor();
    }

    private void AddToHistory(TimerTask task)
    {
        // Check if already in history to avoid duplicates
        var existing = History.FirstOrDefault(t => t.Title == task.Title && t.Duration == task.Duration);
        if (existing != null)
        {
            History.Remove(existing);
        }

        History.Insert(0, task);
        if (History.Count > 50) History.RemoveAt(50); // Increased limit for user presets
        SaveHistory();
    }

    private void SavePreset(TimerTask task)
    {
        if (EditingPreset != null)
        {
            int index = History.IndexOf(EditingPreset);
            if (index >= 0)
            {
                History[index] = task;
                SaveHistory();
                return;
            }
        }

        AddToHistory(task);
    }

    private void SaveHistory()
    {
        _persistenceService.Save("history.json", History.ToList());
    }

    private void ClearPresetEditor()
    {
        EditingPreset = null;
        PresetEditStatus = "Add to Presets";
        NewTaskTitle = string.Empty;
        NewTaskNotificationText = string.Empty;
    }

    private static string FormatDuration(TimeSpan duration)
    {
        return duration.ToString(@"hh\:mm\:ss", CultureInfo.InvariantCulture);
    }

    private void LoadHistory()
    {
        var savedHistory = _persistenceService.Load<System.Collections.Generic.List<TimerTask>>("history.json");
        if (savedHistory != null)
        {
            History.Clear();
            foreach (var task in savedHistory)
            {
                History.Add(task);
            }
        }
    }

    private void LoadDefaultPresets()
    {
        if (!History.Any())
        {
            History.Add(new TimerTask("Study", TimeSpan.FromMinutes(25)));
            History.Add(new TimerTask("Short Break", TimeSpan.FromMinutes(5)));
            History.Add(new TimerTask("Long Break", TimeSpan.FromMinutes(15)));
        }
    }

    [RelayCommand]
    private void ApplyTheme()
    {
        var theme = BuildThemeFromInputs();
        _themeService.ApplyTheme(theme);
        _persistenceService.Save("theme.json", theme);
    }

    [RelayCommand]
    private void ResetTheme()
    {
        ApplyThemeToInputs(new ThemeConfiguration());
        ApplyTheme();
    }

    [RelayCommand]
    private void ExportTheme()
    {
        var dialog = new Microsoft.Win32.SaveFileDialog
        {
            Filter = "Study timer theme (*.json)|*.json|All files (*.*)|*.*",
            FileName = $"{ThemeName}.json"
        };

        if (dialog.ShowDialog() == true)
        {
            _themeService.ExportTheme(BuildThemeFromInputs(), dialog.FileName);
        }
    }

    [RelayCommand]
    private void ImportTheme()
    {
        var dialog = new Microsoft.Win32.OpenFileDialog
        {
            Filter = "Study timer theme (*.json)|*.json|All files (*.*)|*.*"
        };

        if (dialog.ShowDialog() != true) return;

        var importedTheme = _themeService.ImportTheme(dialog.FileName);
        if (importedTheme == null) return;

        ApplyThemeToInputs(importedTheme);
        ApplyTheme();
    }

    [RelayCommand]
    private void PickColor(string target)
    {
        var currentHex = target switch
        {
            "Background" => BackgroundColor,
            "Primary" => PrimaryColor,
            "Secondary" => SecondaryColor,
            "Text" => TextColor,
            _ => "#FFFFFF"
        };

        using var dialog = new Forms.ColorDialog
        {
            AllowFullOpen = true,
            FullOpen = true,
            Color = ParseDrawingColor(currentHex)
        };

        if (dialog.ShowDialog() != Forms.DialogResult.OK) return;

        var selectedHex = $"#{dialog.Color.R:X2}{dialog.Color.G:X2}{dialog.Color.B:X2}";
        switch (target)
        {
            case "Background":
                BackgroundColor = selectedHex;
                break;
            case "Primary":
                PrimaryColor = selectedHex;
                break;
            case "Secondary":
                SecondaryColor = selectedHex;
                break;
            case "Text":
                TextColor = selectedHex;
                break;
        }

        ApplyTheme();
    }

    [RelayCommand]
    private void BrowseBackgroundImage()
    {
        var path = PickFile("Image files (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp|All files (*.*)|*.*");
        if (!string.IsNullOrEmpty(path))
        {
            BackgroundImagePath = path;
        }
    }

    [RelayCommand]
    private void ClearBackgroundImage()
    {
        BackgroundImagePath = string.Empty;
    }

    [RelayCommand]
    private void BrowseNotificationSound()
    {
        var path = PickFile("Audio files (*.wav;*.mp3;*.wma)|*.wav;*.mp3;*.wma|All files (*.*)|*.*");
        if (!string.IsNullOrEmpty(path))
        {
            NotificationSoundPath = path;
        }
    }

    [RelayCommand]
    private void ClearNotificationSound()
    {
        NotificationSoundPath = string.Empty;
    }

    [RelayCommand]
    private void BrowseCursor()
    {
        var path = PickFile("Cursor files (*.cur;*.ani)|*.cur;*.ani|All files (*.*)|*.*");
        if (!string.IsNullOrEmpty(path))
        {
            CursorPath = path;
        }
    }

    [RelayCommand]
    private void ClearCursor()
    {
        CursorPath = string.Empty;
    }

    [RelayCommand]
    private void AddFloatingIcon()
    {
        var path = PickFile("Image files (*.png;*.jpg;*.jpeg;*.bmp;*.gif)|*.png;*.jpg;*.jpeg;*.bmp;*.gif|All files (*.*)|*.*");
        if (string.IsNullOrEmpty(path)) return;

        FloatingIcons.Add(new FloatingIcon
        {
            ImagePath = path,
            X = 48 + FloatingIcons.Count * 24,
            Y = 48 + FloatingIcons.Count * 24
        });
        SaveFloatingIcons();
    }

    [RelayCommand]
    private void RemoveFloatingIcon(FloatingIcon icon)
    {
        FloatingIcons.Remove(icon);
        SaveFloatingIcons();
    }

    [RelayCommand]
    private void IncreaseFloatingIconSize(FloatingIcon icon)
    {
        icon.Size = Math.Min(icon.Size + 16, 320);
        SaveFloatingIcons();
    }

    [RelayCommand]
    private void DecreaseFloatingIconSize(FloatingIcon icon)
    {
        icon.Size = Math.Max(icon.Size - 16, 32);
        SaveFloatingIcons();
    }

    [RelayCommand]
    private void IncreaseFloatingIconOpacity(FloatingIcon icon)
    {
        icon.Opacity = Math.Min(icon.Opacity + 0.1, 1);
        SaveFloatingIcons();
    }

    [RelayCommand]
    private void DecreaseFloatingIconOpacity(FloatingIcon icon)
    {
        icon.Opacity = Math.Max(icon.Opacity - 0.1, 0.1);
        SaveFloatingIcons();
    }

    public void UpdateFloatingIconPosition(FloatingIcon icon, double x, double y)
    {
        icon.X = Math.Max(0, x);
        icon.Y = Math.Max(0, y);
        SaveFloatingIcons();
    }

    [RelayCommand]
    private void TestNotification()
    {
        _notificationService.ShowNotification(new TimerTask("Test Notification", TimeSpan.FromSeconds(1), "Your notification settings are active."));
    }

    private string? PickFile(string filter)
    {
        var dialog = new Microsoft.Win32.OpenFileDialog { Filter = filter };
        return dialog.ShowDialog() == true ? dialog.FileName : null;
    }

    private static Drawing.Color ParseDrawingColor(string hexColor)
    {
        try
        {
            return Drawing.ColorTranslator.FromHtml(hexColor);
        }
        catch
        {
            return Drawing.Color.White;
        }
    }

    private ThemeConfiguration BuildThemeFromInputs()
    {
        return new ThemeConfiguration
        {
            Name = ThemeName,
            BackgroundColor = BackgroundColor,
            PrimaryColor = PrimaryColor,
            SecondaryColor = SecondaryColor,
            TextColor = TextColor,
            CursorPath = string.IsNullOrWhiteSpace(CursorPath) ? null : CursorPath,
            BackgroundImagePath = string.IsNullOrWhiteSpace(BackgroundImagePath) ? null : BackgroundImagePath,
            BackgroundImageOpacity = Math.Clamp(BackgroundImageOpacity, 0, 1),
            NotificationSoundPath = string.IsNullOrWhiteSpace(NotificationSoundPath) ? null : NotificationSoundPath,
            NotificationAnimation = NotificationAnimation
        };
    }

    private void LoadFloatingIcons()
    {
        var savedIcons = _persistenceService.Load<List<FloatingIcon>>("floating-icons.json");
        if (savedIcons == null) return;

        FloatingIcons.Clear();
        foreach (var icon in savedIcons.Where(icon => !string.IsNullOrWhiteSpace(icon.ImagePath)))
        {
            FloatingIcons.Add(icon);
        }
    }

    private void SaveFloatingIcons()
    {
        _persistenceService.Save("floating-icons.json", FloatingIcons.ToList());
    }

    private void LoadThemeSettings()
    {
        var savedTheme = _persistenceService.Load<ThemeConfiguration>("theme.json") ?? new ThemeConfiguration();
        ApplyThemeToInputs(savedTheme);
        _themeService.ApplyTheme(savedTheme);
    }

    private void ApplyThemeToInputs(ThemeConfiguration theme)
    {
        ThemeName = theme.Name;
        BackgroundColor = theme.BackgroundColor;
        PrimaryColor = theme.PrimaryColor;
        SecondaryColor = theme.SecondaryColor;
        TextColor = theme.TextColor;
        CursorPath = theme.CursorPath ?? string.Empty;
        BackgroundImagePath = theme.BackgroundImagePath ?? string.Empty;
        BackgroundImageOpacity = Math.Clamp(theme.BackgroundImageOpacity, 0, 1);
        NotificationSoundPath = theme.NotificationSoundPath ?? string.Empty;
        NotificationAnimation = NotificationAnimationOptions.Contains(theme.NotificationAnimation)
            ? theme.NotificationAnimation
            : "Fade";
    }

    // IDropTarget Implementation
    void GongSolutions.Wpf.DragDrop.IDropTarget.DragOver(IDropInfo dropInfo)
    {
        if (dropInfo.Data is TimerTask && dropInfo.TargetItem is TimerTask)
        {
            dropInfo.DropTargetAdorner = DropTargetAdorners.Insert;
            dropInfo.Effects = System.Windows.DragDropEffects.Move;
        }
    }

    void GongSolutions.Wpf.DragDrop.IDropTarget.Drop(IDropInfo dropInfo)
    {
        if (dropInfo.Data is TimerTask sourceItem)
        {
            int oldIndex = Queue.IndexOf(sourceItem);
            int newIndex = dropInfo.InsertIndex;

            if (newIndex > oldIndex) newIndex--; // Adjust for removal
            if (newIndex < 0) newIndex = 0;

            _timerService.MoveTask(oldIndex, newIndex);
            UpdateState();
        }
    }
}

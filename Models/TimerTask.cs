using System;

namespace StudyTimerApp.Models;

public class TimerTask
{
    public string Title { get; set; } = string.Empty;
    public TimeSpan Duration { get; set; }
    public string NotificationText { get; set; } = string.Empty;

    public TimerTask() { }

    public TimerTask(string title, TimeSpan duration, string notificationText = "")
    {
        Title = title;
        Duration = duration;
        NotificationText = string.IsNullOrEmpty(notificationText) ? $"Time for {title} is up!" : notificationText;
    }
}

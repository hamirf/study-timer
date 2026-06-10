using System.Windows.Media;
using StudyTimerApp.Models;
using StudyTimerApp.Views;

namespace StudyTimerApp.Services;

public class NotificationService : INotificationService
{
    private readonly IThemeService _themeService;

    public NotificationService(IThemeService themeService)
    {
        _themeService = themeService;
    }

    public void ShowNotification(TimerTask task)
    {
        System.Windows.Application.Current.Dispatcher.Invoke(() =>
        {
            PlayNotificationSound();

            var notificationWindow = new NotificationWindow(task, _themeService.CurrentTheme.NotificationAnimation)
            {
                Topmost = true
            };
            
            notificationWindow.Show();
        });
    }

    private void PlayNotificationSound()
    {
        var soundPath = _themeService.CurrentTheme.NotificationSoundPath;
        if (string.IsNullOrWhiteSpace(soundPath) || !System.IO.File.Exists(soundPath))
        {
            System.Media.SystemSounds.Exclamation.Play();
            return;
        }

        try
        {
            var player = new MediaPlayer();
            player.Open(new Uri(soundPath, UriKind.Absolute));
            player.MediaEnded += (_, _) => player.Close();
            player.MediaFailed += (_, _) => player.Close();
            player.Play();
        }
        catch
        {
            System.Media.SystemSounds.Exclamation.Play();
        }
    }
}

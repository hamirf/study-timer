using System.Windows;
using StudyTimerApp.Models;

namespace StudyTimerApp.Services;

public interface INotificationService
{
    void ShowNotification(TimerTask task);
}
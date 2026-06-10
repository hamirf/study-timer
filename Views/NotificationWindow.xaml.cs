using System;
using System.Windows;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using StudyTimerApp.Models;

namespace StudyTimerApp.Views;

public partial class NotificationWindow : Window
{
    private readonly DispatcherTimer _closeTimer;

    public NotificationWindow(TimerTask task, string animation)
    {
        InitializeComponent();
        
        TitleText.Text = task.Title;
        MessageText.Text = string.IsNullOrEmpty(task.NotificationText) 
            ? $"Time for {task.Title} is up!" 
            : task.NotificationText;

        // Position bottom right
        Left = SystemParameters.WorkArea.Right - Width - 10;
        Top = SystemParameters.WorkArea.Bottom - Height - 10;

        _closeTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(5)
        };
        _closeTimer.Tick += (s, e) => Close();
        _closeTimer.Start();

        Loaded += (_, _) => RunOpeningAnimation(animation);
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void RunOpeningAnimation(string animation)
    {
        animation = animation.Trim().ToLowerInvariant();

        if (animation == "slide")
        {
            var startLeft = Left + Width;
            var targetLeft = Left;
            Left = startLeft;

            BeginAnimation(LeftProperty, new DoubleAnimation
            {
                From = startLeft,
                To = targetLeft,
                Duration = TimeSpan.FromMilliseconds(350),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            });
            return;
        }

        Opacity = 0;
        BeginAnimation(OpacityProperty, new DoubleAnimation
        {
            From = 0,
            To = 1,
            Duration = TimeSpan.FromMilliseconds(350)
        });
    }
}

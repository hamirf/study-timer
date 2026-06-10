using System.Windows;
using System.Windows.Input;
using H.NotifyIcon;
using StudyTimerApp.Models;
using StudyTimerApp.ViewModels;

namespace StudyTimerApp.Views;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private bool _isExitRequested;
    private FloatingIcon? _draggedFloatingIcon;
    private System.Windows.Point _floatingIconDragOffset;

    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;

        Loaded += MainWindow_Loaded;
        StateChanged += MainWindow_StateChanged;
    }

    private void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        if (Resources["NotifyIcon"] is TaskbarIcon notifyIcon)
        {
            notifyIcon.ForceCreate();
        }
    }

    private void MainWindow_StateChanged(object? sender, EventArgs e)
    {
        if (WindowState == WindowState.Minimized)
        {
            Hide();
        }
    }

    protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
    {
        if (!_isExitRequested)
        {
            e.Cancel = true;
            Hide();
            return;
        }

        if (Resources["NotifyIcon"] is TaskbarIcon notifyIcon)
        {
            notifyIcon.Dispose();
        }

        base.OnClosing(e);
    }

    private void NotifyIcon_TrayLeftMouseDoubleClick(object sender, RoutedEventArgs e)
    {
        ShowMainWindow();
    }

    private void Show_Click(object sender, RoutedEventArgs e)
    {
        ShowMainWindow();
    }

    private void Exit_Click(object sender, RoutedEventArgs e)
    {
        _isExitRequested = true;
        Close();
    }

    private void ShowMainWindow()
    {
        Show();
        WindowState = WindowState.Normal;
        Activate();
    }

    private void FloatingIcon_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (sender is not FrameworkElement element || element.DataContext is not FloatingIcon icon) return;

        _draggedFloatingIcon = icon;
        _floatingIconDragOffset = e.GetPosition(element);
        element.CaptureMouse();
        e.Handled = true;
    }

    private void FloatingIcon_MouseMove(object sender, System.Windows.Input.MouseEventArgs e)
    {
        if (_draggedFloatingIcon == null || e.LeftButton != MouseButtonState.Pressed) return;

        var position = e.GetPosition(FloatingIconLayer);
        _draggedFloatingIcon.X = Math.Max(0, position.X - _floatingIconDragOffset.X);
        _draggedFloatingIcon.Y = Math.Max(0, position.Y - _floatingIconDragOffset.Y);
    }

    private void FloatingIcon_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        if (sender is FrameworkElement element)
        {
            element.ReleaseMouseCapture();
        }

        if (_draggedFloatingIcon != null && DataContext is MainViewModel viewModel)
        {
            viewModel.UpdateFloatingIconPosition(_draggedFloatingIcon, _draggedFloatingIcon.X, _draggedFloatingIcon.Y);
        }

        _draggedFloatingIcon = null;
        e.Handled = true;
    }
}

using System.IO;
using System.Windows.Media.Imaging;
using StudyTimerApp.Models;
using Newtonsoft.Json;
using WpfApplication = System.Windows.Application;
using WpfBrushes = System.Windows.Media.Brushes;
using WpfColor = System.Windows.Media.Color;
using WpfColorConverter = System.Windows.Media.ColorConverter;
using WpfCursor = System.Windows.Input.Cursor;
using WpfCursors = System.Windows.Input.Cursors;
using WpfImageBrush = System.Windows.Media.ImageBrush;
using WpfSolidColorBrush = System.Windows.Media.SolidColorBrush;
using WpfStretch = System.Windows.Media.Stretch;
using WpfWindow = System.Windows.Window;

namespace StudyTimerApp.Services;

public class ThemeService : IThemeService
{
    private ThemeConfiguration _currentTheme = new();
    public ThemeConfiguration CurrentTheme => _currentTheme;

    public void ApplyTheme(ThemeConfiguration theme)
    {
        _currentTheme = theme;

        UpdateResource("Theme.BackgroundBrush", theme.BackgroundColor);
        UpdateResource("Theme.PrimaryBrush", theme.PrimaryColor);
        UpdateResource("Theme.SecondaryBrush", theme.SecondaryColor);
        UpdateResource("Theme.TextBrush", theme.TextColor);
        UpdateBackgroundImage(theme.BackgroundImagePath, theme.BackgroundImageOpacity);

        ApplyCursor(theme.CursorPath);
    }

    private void UpdateResource(string key, string hexColor)
    {
        try
        {
            var color = (WpfColor)WpfColorConverter.ConvertFromString(hexColor);
            WpfApplication.Current.Resources[key] = new WpfSolidColorBrush(color);
        }
        catch
        {
            // Fallback or log error
        }
    }

    private void UpdateBackgroundImage(string? path, double opacity)
    {
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
        {
            WpfApplication.Current.Resources["Theme.BackgroundImageBrush"] = WpfBrushes.Transparent;
            return;
        }

        try
        {
            var imageBrush = new WpfImageBrush
            {
                ImageSource = new BitmapImage(new Uri(path, UriKind.Absolute)),
                Stretch = WpfStretch.UniformToFill,
                Opacity = Math.Clamp(opacity, 0, 1)
            };

            WpfApplication.Current.Resources["Theme.BackgroundImageBrush"] = imageBrush;
        }
        catch
        {
            WpfApplication.Current.Resources["Theme.BackgroundImageBrush"] = WpfBrushes.Transparent;
        }
    }

    private void ApplyCursor(string? path)
    {
        if (string.IsNullOrEmpty(path) || !File.Exists(path))
        {
            foreach (WpfWindow window in WpfApplication.Current.Windows)
            {
                window.Cursor = WpfCursors.Arrow;
            }
            return;
        }

        try
        {
            var cursor = new WpfCursor(path);
            foreach (WpfWindow window in WpfApplication.Current.Windows)
            {
                window.Cursor = cursor;
            }
        }
        catch
        {
            // Invalid cursor file
        }
    }

    public void ExportTheme(ThemeConfiguration theme, string filePath)
    {
        string json = JsonConvert.SerializeObject(theme, Formatting.Indented);
        File.WriteAllText(filePath, json);
    }

    public ThemeConfiguration? ImportTheme(string filePath)
    {
        if (!File.Exists(filePath)) return null;
        
        try
        {
            string json = File.ReadAllText(filePath);
            return JsonConvert.DeserializeObject<ThemeConfiguration>(json);
        }
        catch
        {
            return null;
        }
    }
}

using System;
using StudyTimerApp.Models;

namespace StudyTimerApp.Services;

public interface IThemeService
{
    ThemeConfiguration CurrentTheme { get; }
    void ApplyTheme(ThemeConfiguration theme);
    void ExportTheme(ThemeConfiguration theme, string filePath);
    ThemeConfiguration? ImportTheme(string filePath);
}
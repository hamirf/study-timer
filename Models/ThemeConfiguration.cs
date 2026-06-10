namespace StudyTimerApp.Models;

public class ThemeConfiguration
{
    public string Name { get; set; } = "Default";
    public string BackgroundColor { get; set; } = "#FFFFFF";
    public string PrimaryColor { get; set; } = "#0078D7";
    public string SecondaryColor { get; set; } = "#F3F3F3";
    public string TextColor { get; set; } = "#000000";
    public string? CursorPath { get; set; }
    public string? BackgroundImagePath { get; set; }
    public double BackgroundImageOpacity { get; set; } = 0.2;
    public string? NotificationSoundPath { get; set; }
    public string NotificationAnimation { get; set; } = "Fade";
}

using CommunityToolkit.Mvvm.ComponentModel;

namespace StudyTimerApp.Models;

public partial class FloatingIcon : ObservableObject
{
    [ObservableProperty]
    private string _imagePath = string.Empty;

    [ObservableProperty]
    private double _x = 40;

    [ObservableProperty]
    private double _y = 40;

    [ObservableProperty]
    private double _size = 96;

    [ObservableProperty]
    private double _opacity = 0.85;

    public string DisplayName => System.IO.Path.GetFileNameWithoutExtension(ImagePath);
}

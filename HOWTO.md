# How To: Study Timer App

## Development Environment
- .NET 10.0 SDK
- WPF Framework

## Building the Application
Run the following command in the `src/StudyTimerApp` directory:
```bash
dotnet build
```

## Running Tests
Run the lightweight test runner from the repository root:
```bash
dotnet run --project src/StudyTimerApp.Tests
```

## Running the Application
```bash
dotnet run
```

## Key Features
- **MVVM**: Using CommunityToolkit.Mvvm.
- **Dependency Injection**: Using Microsoft.Extensions.DependencyInjection.
- **Theming**: Resource dictionaries in `Resources/Themes`.
- **System Tray**: H.NotifyIcon.Wpf integration.
- **Settings Storage**: User presets and theme settings are stored under `%AppData%\StudyTimerApp`.
- **Theme Import/Export**: Use the main window's Theme and Notifications panel to save or load theme JSON files.
- **Background Mode**: Closing or minimizing the main window hides it to the tray; use the tray menu's Exit command to quit.

# Changelog - Study Timer App

## [0.1.0] - 2026-06-10
### Added
- Initial project setup with .NET 10.0 and WPF.
- Installed NuGet packages: CommunityToolkit.Mvvm, Microsoft.Extensions.DependencyInjection, H.NotifyIcon.Wpf, Newtonsoft.Json.
- Established project folder structure (Models, ViewModels, Views, Services, Resources).
- Created HOWTO.md and CHANGELOG.md.

## [0.2.0] - 2026-06-10
### Added
- Added editable theme settings for colors, cursor, background image, image opacity, notification sound, and popup animation.
- Added theme import/export from JSON files.
- Added custom notification text for timers.
- Added tray icon with show and exit commands.
- Added close-to-tray and minimize-to-tray behavior.
- Added notification sound playback with a system sound fallback.
- Added preset edit and delete controls.
- Added scrollbars for smaller window sizes.
- Forced tray icon creation when the main window loads.
- Improved the main layout into aligned timer, queue, presets, and settings panels.
- Increased icon action button sizing to prevent reorder, edit, and delete glyph clipping.

## [0.2.1] - 2026-06-10
### Added
- Added a lightweight test runner for timer task defaults and timer service queue/state behavior.
- Documented the test command in HOWTO.md.

### Fixed
- Resolved Windows Forms and WPF namespace ambiguities introduced by native dialog support.

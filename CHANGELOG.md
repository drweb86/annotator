# 2026.12.16
(unpublished)

## New Features
- Options window, opened from the About menu. The projects folder can be changed there, and the Print Screen hotkey and start-with-system options moved into it.

## Changes
- Avalonia 12.2.2 with the Fluent2 theme. SkiaSharp stays on 3.119.4, which is the version Avalonia 12.2.2 is built against.
- SharpHook 8.0.3, which bundles libuiohook 2.0.3.
- Tests: Microsoft.NET.Test.Sdk 18.13.0, xunit.runner.visualstudio 4.0.2, and xunit.v3 4.0.4.

## Bug Fixes
- Fix icon borders.

# 2026.11.12

## Changes
- Upgrade to .NET 11. Runtime async is enabled for CoreCLR projects. Android, iOS, and Browser leave it off, because that preview does not run on Mono.
- Avalonia 12.1.6, SharpHook 8.0.1, Microsoft.NET.Test.Sdk 18.12.0, and xunit.v3 4.0.3. SkiaSharp stays on 3.119.4, which is the version Avalonia 12.1.6 is built against.

## New Features
- Linux packages for Debian and Ubuntu (.deb), Fedora and openSUSE (.rpm), Arch (.pkg.tar.zst), and a glibc tarball, each for amd64 and arm64.

## Bug Fixes
- Microsoft Store taskbar icon no longer has a black background behind the cat.
- Print Screen is consumed by this app, so Windows Snipping Tool no longer overlays and corrupts the capture.

# 2026.09.26

## Changes
- Documents.

# 2026.09.14

## New Features
- In-app License window with translations for supported languages.
- In-app Privacy window (English for review) and a privacy folder with a language selector page.
- Option to start Screenshot Annotator with the system, next to the Print Screen hotkey option.
- Microsoft Store MSIX packages (x64 and arm64).

## Changes
- Fixup License.
- Update some libraries.

## Bug Fixes
- Print Screen selector window now stays on top of other windows.

# 2026.07.14

## Changes
- Update some libraries.
- Warning if Tesseract is missing during OCR.

## Bug Fixes
- It was not possible to see OCR capabilities during all area selection and small text selection.

# 2026.06.14

## New Features
- Each release might have different cat icon.
- Shape extensibility model (preview). It is possible to define own shapes, and have them separately under application or user special folders.
- **OCR (Optical Character Recognition)**: When a selection area is active, floating action buttons now appear — Copy, Delete, and Extract Text. Clicking Extract Text opens the OCR window.
  - **Windows**: Uses the built-in Windows OCR engine (`Windows.Media.Ocr`), available on Windows 10 and 11. No additional software required.
  - **Windows & Linux**: Tesseract OCR is supported if installed and available in the system PATH.
  - The engine preference and selected languages are remembered between sessions.
  - Multiple OCR languages can be selected simultaneously.
  - Recognized text is displayed in an editable text box for easy copying and minor corrections.
  - A random cat appears in the OCR window, because why not.

## Bug Fixes
- Localize the Desktop/Menu icons.

## Changes
- Update some libraries.
- Artifact names became better.

# 2026.04.30.2

## New Features
- Added 18 new languages: Amharic, Burmese, Dutch, Filipino, Gujarati,
  Hausa, Kannada, Khmer, Nepali, Odia, Pashto, Persian, Polish,
  Punjabi, Sinhala, Swahili, Thai, Yoruba.
- Added 16 more languages: Azerbaijani, Cebuano, Czech, Greek, Hebrew,
  Hungarian, Igbo, Kazakh, Malay, Romanian, Serbian, Sindhi, Somali,
  Swedish, Uzbek, Zulu.
- Setup is multilanguage (Polish, Dutch, Thai, Persian, Czech, Greek, Hungarian,
  Romanian, Serbian, Swedish; others fall back to English).
- Cat watching under mouse idle. Cats with scissors for cuts.
- Cut out area became catified.

## Bug Fixes
- High CPU usage on close. Global hot key service was not disposed, that triggered app not being properly shutdown and causing 100% CPU usage.
You need to restart the Windows before installing the update.
- Stabilization for Ubuntu.

## Changes
- Update some libraries.

# 2026.04.23

## New Features
- [Windows, Ubuntu] Print Screen key now triggers the screenshot function globally, even when the app is in the background or minimized.
- Options menu (under the app menu, below License) with a checkbox to enable or disable the Print Screen hotkey. Enabled by default.

## Bug Fixes
- Scrollbar was reset during double click on figure.

# 2026.04.20

## Changes
- Upgrade Avalonia to v12.

## New Features
- [Ubuntu] deb packages and repository are created.
If you have it installed via script, you have now Apt-get way.
- Increase security of supply chain. Windows Setup and binaries are created at server via Github Actions.

# 2026.04.08

## Bug Fixes
- Delete button is not visible.

## New Features
- Add idle cat with lazer eyes, 2 variations shown randomly.

# 2026.04.06

## New Features
- Enable mouse wheel for scroll images in projects area.
- During saving, png file is nearby saved, so user could use it in explorer in any app he would like, as well as do search.
- Unhandled Exceptions handling.
- Escape closes screenshot selection window.
- More languages.
- Scrollbars for large screenshots.

## Changes
- Update checker is collapsed by default and looks beautifully.
- Projects are collapsed when click on Projects.
- Improve perfomance during adding new image.
- Screenshot preview screen became of same size as screen.
- Icon was updated to less ugly yet somewhat funny.

## Bug Fixes
- After making trims, if i select all area and copy - initial image is copied.
- On deletion or import of image, selection area was not cleared.

# 2026.02.25

## Changes
- Dark theme is enforced.
- Installer required windows version removed for win-get support.

# 2026.02.17

## New Features
- Properties of text.
- Properties of arrow.
- Properties of markdown region.
- Ctrl+C/Ctrl+V works for shapes.
- Drag and Drop for images into app.

## Changes
- During saving preview or export, any selected shape gets unselected.
- Add export to toolbar near import to toolbar.
- Blue selection is removed.

## Bug Fixes
- Pasting of screenshot did not work for Windows.
- During export of figures that are outside of backgrouind image - they were trimmed.

# 2026.01.23

## Changes
- V-cut, H-cut icons were changed.

## Bug Fixes
- Selection area on taking screenshot or switching between screeenshots is not removed!
- Selection with Ctrl+A not worked after clicking on toolbar or bottom area.
- During taking screenshot previous active project was not saved and changes were lost.
- Cut out areas of image were not saved.

# 2026.01.11

## Bug Fixes
- Single click to open project, not double click.
- Delete button for project was not discoverable.

# 2026.01.10

## New Features
- Translation to Russian, Spanish (Español), Chinese Simplified (简体中文),
German (Deutsch), Japanese (日本語),
Portuguese Brazilian (Português do Brasil), Korean (한국어)

# 2026.01.09

## New Features
- Vertical and horizontal cut tools.

## Changes
- (Ubuntu) installation is simplified.

## Bug Fixes
- (Ubuntu) Screenshot: fails to make screenshots (critical).
- Fix menu visibility on light theme.
- Fix textbox color on light theme.
- Fix autosave on window close.

# 2026.01.07

## New Features
- Easier screenshot capturing.
- Update check.

## Bug Fixes
- (Ubuntu) Screenshot: fails to make screenshots (critical)
- (Ubuntu) Callout tool: during text editing - text background and foreground is white in textbox editor, so its impossible to see text
- (Ubuntu) Note tool: same issue during text editing - text background and foreground is white in textbox editor
- (Ubuntu) Menu and submenu background is white, foreground is black
- (Ubuntu) Projects area: Word "Projects" is black, hard to distinguish
- During clicking on New project: selection tool is not removed
- (Ubuntu) Tooltip in toolbar: white text on white background (hard to see text)
- Apart of that in Note and Callout tool long text is not splitted into several lines when user exits editor

# 2026.01.06

## New Features

- Note, border, selection, blur tools.
- Selection tool allows to delete portion of background image (Del button) or copy to clipboard (Ctrl+C) portion or result image.
- Export project/image, Import project/image.
- Active project name is shown.

## Bug Fixes

- Import images did not save project
- New did not save project.
- Icon.
- Export to images was not using selected format.

# 2025.12.29

## New Features

- Remove for Windows title, put version of application in the title.
- Screenshot tool.
- Arrow tool.
- Copy to clipboard.
- List of projects.
- Callout tool.

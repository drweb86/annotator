using Avalonia.Controls;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ScreenshotAnnotator.Resources;
using ScreenshotAnnotator.Services;
using NLog;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ScreenshotAnnotator.ViewModels;

public partial class OptionsViewModel : ViewModelBase
{
    private readonly IApplicationSettings _settings;
    private readonly TopLevel _topLevel;
    private static readonly Logger Logger = LoggingService.GetLogger(nameof(OptionsViewModel));

    public OptionsViewModel()
        : this(AllServices.ApplicationSettings, null!)
    {
    }

    public OptionsViewModel(IApplicationSettings settings, TopLevel topLevel)
    {
        _settings = settings;
        _topLevel = topLevel;
    }

    public string ProjectsFolder =>
        string.IsNullOrWhiteSpace(_settings.Settings.ProjectsFolder)
            ? ProjectManager.DefaultProjectsFolder
            : _settings.Settings.ProjectsFolder;

    public bool HasCustomProjectsFolder =>
        !string.IsNullOrWhiteSpace(_settings.Settings.ProjectsFolder);

    public bool EnablePrintScreenHotkey
    {
        get => _settings.Settings.EnablePrintScreenHotkey;
        set
        {
            _settings.Settings.EnablePrintScreenHotkey = value;
            _settings.Save();
            AllServices.GlobalHotkeyService.Enabled = value;
            OnPropertyChanged();
        }
    }

    public bool StartWithSystemSupported => StartupWithSystemService.IsSupported;

    public bool StartWithSystem
    {
        get => _settings.Settings.StartWithSystem;
        set
        {
            if (_settings.Settings.StartWithSystem == value)
                return;
            _settings.Settings.StartWithSystem = value;
            _settings.Save();
            OnPropertyChanged();
            _ = ApplyStartWithSystemAsync(_settings, value, this);
        }
    }

    public static Task ApplyStartWithSystemAsync(bool enabled) =>
        ApplyStartWithSystemAsync(AllServices.ApplicationSettings, enabled, null);

    private static async Task ApplyStartWithSystemAsync(
        IApplicationSettings settings, bool enabled, OptionsViewModel? viewModel)
    {
        try
        {
            await StartupWithSystemService.SetEnabledAsync(enabled);
            var actual = await StartupWithSystemService.GetEnabledAsync();
            if (actual == settings.Settings.StartWithSystem)
                return;

            settings.Settings.StartWithSystem = actual;
            settings.Save();
            viewModel?.OnPropertyChanged(nameof(StartWithSystem));
        }
        catch (Exception ex)
        {
            Logger.Warn(ex, "Failed to update start-with-system.");
        }
    }

    [RelayCommand]
    private async Task BrowseProjectsFolder()
    {
        var folders = await _topLevel.StorageProvider.OpenFolderPickerAsync(
            new FolderPickerOpenOptions
            {
                AllowMultiple = false,
                Title = Strings.Options_BrowseProjectsFolder
            });
        var path = folders.FirstOrDefault()?.TryGetLocalPath();
        if (string.IsNullOrWhiteSpace(path))
            return;

        _settings.Settings.ProjectsFolder = path;
        _settings.Save();
        OnPropertyChanged(nameof(ProjectsFolder));
        OnPropertyChanged(nameof(HasCustomProjectsFolder));
    }

    [RelayCommand]
    private void ResetProjectsFolder()
    {
        _settings.Settings.ProjectsFolder = null;
        _settings.Save();
        OnPropertyChanged(nameof(ProjectsFolder));
        OnPropertyChanged(nameof(HasCustomProjectsFolder));
    }
}

using System.IO;
using System.Text.Json;
using ScreenshotAnnotator.Services;
using Xunit;

namespace ScreenshotAnnotator.Tests;

public class ApplicationSettingsTests
{
    private static string SettingsFilePath =>
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            CopyrightInfo.ApplicationId,
            "settings-v1.json");

    private static string SettingsDirectoryPath =>
        Path.GetDirectoryName(SettingsFilePath)!;

    [Fact]
    public void Load_missing_file_returns_defaults()
    {
        var fs = new FakeFileSystem();
        var settings = new ApplicationSettings(fs);

        Assert.False(fs.FileExists(SettingsFilePath));
        Assert.True(settings.Settings.IsFileBrowserVisible);
        Assert.Equal(0x64FFFF00u, settings.Settings.SelectedHighlighterColorArgb);
    }

    [Fact]
    public void Load_existing_file_restores_properties()
    {
        var fs = new FakeFileSystem();
        fs.EnsureDirectoryExists(SettingsDirectoryPath);
        fs.WriteAllText(SettingsFilePath, """
            {
              "IsFileBrowserVisible": false,
              "SelectedHighlighterColorArgb": 4278190080
            }
            """);

        var settings = new ApplicationSettings(fs);

        Assert.False(settings.Settings.IsFileBrowserVisible);
        Assert.Equal(4278190080u, settings.Settings.SelectedHighlighterColorArgb);
    }

    [Fact]
    public void Save_writes_indented_json_round_trips()
    {
        var fs = new FakeFileSystem();
        var settings = new ApplicationSettings(fs);
        settings.Settings.IsFileBrowserVisible = false;
        settings.Settings.SelectedHighlighterColorArgb = 12345;
        settings.Save();

        Assert.True(fs.FileExists(SettingsFilePath));
        Assert.Contains(SettingsDirectoryPath, fs.CreatedDirectories);
        var raw = fs.ReadAllText(SettingsFilePath);
        using var doc = JsonDocument.Parse(raw);
        Assert.True(doc.RootElement.TryGetProperty("IsFileBrowserVisible", out var vis));
        Assert.False(vis.GetBoolean());
        Assert.Contains('\n', raw);

        var loaded = new ApplicationSettings(fs);
        Assert.False(loaded.Settings.IsFileBrowserVisible);
        Assert.Equal(12345u, loaded.Settings.SelectedHighlighterColorArgb);
    }

    [Fact]
    public void Load_invalid_json_returns_defaults()
    {
        var fs = new FakeFileSystem();
        fs.EnsureDirectoryExists(SettingsDirectoryPath);
        fs.WriteAllText(SettingsFilePath, "not json");

        var settings = new ApplicationSettings(fs);

        Assert.True(settings.Settings.IsFileBrowserVisible);
        Assert.Equal(0x64FFFF00u, settings.Settings.SelectedHighlighterColorArgb);
    }

    [Fact]
    public void Load_missing_projects_folder_stays_null()
    {
        var fs = new FakeFileSystem();
        fs.EnsureDirectoryExists(SettingsDirectoryPath);
        fs.WriteAllText(SettingsFilePath, """
            {
              "IsFileBrowserVisible": true
            }
            """);

        var settings = new ApplicationSettings(fs);

        Assert.Null(settings.Settings.ProjectsFolder);
    }

    [Fact]
    public void Save_projects_folder_round_trips()
    {
        var fs = new FakeFileSystem();
        var settings = new ApplicationSettings(fs);
        settings.Settings.ProjectsFolder = @"D:\Shots";
        settings.Save();

        var loaded = new ApplicationSettings(fs);

        Assert.Equal(@"D:\Shots", loaded.Settings.ProjectsFolder);
    }
}

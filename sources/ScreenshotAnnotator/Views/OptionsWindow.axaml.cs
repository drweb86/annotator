using Avalonia.Controls;
using Avalonia.Interactivity;

namespace ScreenshotAnnotator.Views;

public partial class OptionsWindow : Window
{
    public OptionsWindow()
    {
        InitializeComponent();
    }

    private void OnCloseClick(object? sender, RoutedEventArgs e) => Close();
}

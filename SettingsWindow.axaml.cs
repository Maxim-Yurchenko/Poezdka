
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Poezdka;

public partial class SettingsWindow : Window
{
    public int WidthValue { get; set; } = 450;

    public string BackgroundColor { get; set; } = "#E6E6E6";

    public bool IsApplied { get; private set; }

    public SettingsWindow()
    {
        InitializeComponent();
    }

    public SettingsWindow(string currentColor, double currentWidth)
        : this()
    {
        if (currentColor == "#DCE6F1")
            BlueColorRadio.IsChecked = true;
        else
            GrayColorRadio.IsChecked = true;

        if (currentWidth == 550)
            WideWidthRadio.IsChecked = true;
        else
            NormalWidthRadio.IsChecked = true;
    }

    private void Apply_Click(object? sender, RoutedEventArgs e)
    {
        if (BlueColorRadio.IsChecked == true)
            BackgroundColor = "#DCE6F1";
        else
            BackgroundColor = "#E6E6E6";

        if (WideWidthRadio.IsChecked == true)
            WidthValue = 550;
        else
            WidthValue = 450;

        IsApplied = true;
        Close();
    }

    private void Cancel_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}
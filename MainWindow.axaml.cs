using System;
using System.Globalization;
using System.IO;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace Poezdka;

public partial class MainWindow : Window
{
    private string currentBackgroundColor = "#E6E6E6";

    private static readonly string SettingsPath =
        Path.Combine(AppContext.BaseDirectory, "settings.txt");

    public MainWindow()
    {
        InitializeComponent();
        LoadSettings();
    }

    private void Cost100_Click(object? sender, RoutedEventArgs e)
    {
        Calculate(1);
    }

    private void TripCost_Click(object? sender, RoutedEventArgs e)
    {
        Calculate(2);
    }

    private void Fuel_Click(object? sender, RoutedEventArgs e)
    {
        Calculate(3);
    }

    private bool TryGetNumber(string? text, out double value)
    {
        value = 0;
        if (string.IsNullOrWhiteSpace(text))
            return false;

        text = text.Trim().Replace(',', '.');

        if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
            return false;

        return double.IsFinite(value) && value > 0;
    }

    private void Calculate(int operation)
    {
        string car = CarNameBox.Text ?? "";
        if (string.IsNullOrWhiteSpace(car))
        {
            ResultText.Text = "Введите марку автомобиля.";
            return;
        }

        if (!TryGetNumber(FuelConsumptionBox.Text, out double consumption))
        {
            ResultText.Text = "Расход топлива должен быть числом больше нуля.";
            return;
        }

        if (!TryGetNumber(FuelPriceBox.Text, out double price))
        {
            ResultText.Text = "Цена топлива должна быть числом больше нуля.";
            return;
        }

        double distance = 0;
        if (operation != 1)
        {
            if (!TryGetNumber(DistanceBox.Text, out distance))
            {
                ResultText.Text = "Расстояние должно быть числом больше нуля.";
                return;
            }

            if (RoundTripCheck.IsChecked == true)
                distance = distance * 2;
        }

        if (operation == 1)
        {
            double cost = consumption * price;
            ResultText.Text = $"Автомобиль: {car}\nСтоимость 100 км: {cost:F2} руб.";
        }
        else if (operation == 2)
        {
            double cost = consumption * distance / 100 * price;
            ResultText.Text = $"Автомобиль: {car}\nСтоимость поездки: {cost:F2} руб.";
        }
        else
        {
            double liters = consumption * distance / 100;
            ResultText.Text = $"Автомобиль: {car}\nНеобходимый объём топлива: {liters:F2} л.";
        }
    }

    private void Clear_Click(object? sender, RoutedEventArgs e)
    {
        CarNameBox.Text = "";
        FuelConsumptionBox.Text = "";
        FuelPriceBox.Text = "";
        DistanceBox.Text = "";
        RoundTripCheck.IsChecked = false;
        ResultText.Text = "Введите данные и выберите расчёт.";
    }

    private void Exit_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }

    private void ToggleToolBar_Click(object? sender, RoutedEventArgs e)
    {
        ToolBarPanel.IsVisible = !ToolBarPanel.IsVisible;

        if (ToolBarPanel.IsVisible)
            ToggleToolBarMenuItem.Header = "Скрыть панель инструментов";
        else
            ToggleToolBarMenuItem.Header = "Показать панель инструментов";
    }

    private async void Settings_Click(object? sender, RoutedEventArgs e)
    {
        SettingsWindow settings = new SettingsWindow(currentBackgroundColor, Width);

        await settings.ShowDialog(this);

        if (settings.IsApplied)
        {
            currentBackgroundColor = settings.BackgroundColor;
            Background = new SolidColorBrush(Color.Parse(currentBackgroundColor));
            Width = settings.WidthValue;

            SaveSettings();
        }
    }

    private void SaveSettings()
    {
        try
        {
            using var writer = new StreamWriter(SettingsPath, append: false);
            writer.WriteLine(currentBackgroundColor);
            writer.WriteLine((int)Width);
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }

    private void LoadSettings()
    {
        try
        {
            if (!File.Exists(SettingsPath))
                return;

            string[] lines = File.ReadAllLines(SettingsPath);
            if (lines.Length < 2)
                return;

            string color = lines[0].Trim();
            if (!int.TryParse(lines[1].Trim(), out int width))
                return;

            if (color != "#E6E6E6" && color != "#DCE6F1")
                return;
            if (width != 450 && width != 550)
                return;

            currentBackgroundColor = color;
            Background = new SolidColorBrush(Color.Parse(color));
            Width = width;
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }
}
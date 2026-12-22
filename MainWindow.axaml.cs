using System;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace Poezdka;

public partial class MainWindow : Window
{
    private string currentBackgroundColor = "#E6E6E6";

    private int operation = 1;

    private readonly string[] operationNames =
    {
        "", "Стоимость 100 км", "Стоимость поездки", "Необходимый объём топлива"
    };

    public MainWindow()
    {
        InitializeComponent();

        TextBox[] boxes = { CarNameBox, FuelConsumptionBox, FuelPriceBox, DistanceBox };
        foreach (TextBox box in boxes)
            box.PropertyChanged += Box_PropertyChanged;

        Calculate();
    }

    private void Box_PropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == TextBox.TextProperty)
            Calculate();
    }

    private void Cost100_Click(object? sender, RoutedEventArgs e)
    {
        operation = 1;
        Calculate();
    }

    private void TripCost_Click(object? sender, RoutedEventArgs e)
    {
        operation = 2;
        Calculate();
    }

    private void Fuel_Click(object? sender, RoutedEventArgs e)
    {
        operation = 3;
        Calculate();
    }

    private void RoundTripCheck_Click(object? sender, RoutedEventArgs e)
    {
        Calculate();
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

    private void Calculate()
    {
        string car = CarNameBox.Text ?? "";
        string name = operationNames[operation];

        if (string.IsNullOrWhiteSpace(car)
            && string.IsNullOrWhiteSpace(FuelConsumptionBox.Text)
            && string.IsNullOrWhiteSpace(FuelPriceBox.Text)
            && string.IsNullOrWhiteSpace(DistanceBox.Text))
        {
            ResultText.Text = $"Автомобиль: –\n{name}: –";
            return;
        }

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
        Calculate();
    }

    private void Exit_Click(object? sender, RoutedEventArgs e)
    {
        Close();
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
        }
    }
}
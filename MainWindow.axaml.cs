using System.Globalization;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Poezdka;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

private void CalculateButton_Click(object? sender, RoutedEventArgs e)
{
    string carName = CarName.Text ?? "";
    string consumptionText = FuelConsumption.Text ?? "";
    string priceText = FuelPrice.Text ?? "";
    string distanceText = Distance.Text ?? "";


    if (string.IsNullOrWhiteSpace(carName))
    {
    ResultText.Text = "Введите марку автомобиля!";
    return;
    }

    if (!double.TryParse(consumptionText, NumberStyles.Float,
        CultureInfo.CurrentCulture, out double consumption)
        || !double.IsFinite(consumption) || consumption <= 0)
    {
        ResultText.Text = "Введите корректный расход топлива!";
        return;
    }

    if (!double.TryParse(priceText, NumberStyles.Float,
        CultureInfo.CurrentCulture, out double price)
        || !double.IsFinite(price) || price <= 0)
    {
        ResultText.Text = "Введите корректную цену топлива!";
        return;
    }

    if (!double.TryParse(distanceText, NumberStyles.Float,
    CultureInfo.CurrentCulture, out double distance)
    || !double.IsFinite(distance) || distance <= 0)
    {
        ResultText.Text = "Введите корректное расстояние!";
        return;
    }

    if (Cost100Radio.IsChecked == true)
    {
        double result = consumption * price;
        ResultText.Text =
        $"Автомобиль: {carName}\n" +
        $"Стоимость 100 км: {result:F2} руб.";
    }
    else if (TripCostRadio.IsChecked == true)
    {
        if (RoundTripCheck.IsChecked == true)
        {
            distance *= 2;
        }

    double fuel = consumption * distance / 100;
    double result = fuel * price;

    ResultText.Text =
    $"Автомобиль: {carName}\n" +
    $"Расстояние: {distance:F2} км\n" +
    $"Стоимость поездки: {result:F2} руб.";
    }
    else if (FuelAmountRadio.IsChecked == true)
    {
    if (RoundTripCheck.IsChecked == true)
        {
            distance *= 2;
        }

    double result = consumption * distance / 100;

    ResultText.Text =
    $"Автомобиль: {carName}\n" +
    $"Необходимый объём топлива: {result:F2} л.";
    }
    else
    {
        ResultText.Text = "Выберите операцию!";
    }
    }
}


using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Poezdka;

public partial class MainWindow : Window
{
    private string carName = "";
    private string fuelConsumption = "";
    private string fuelPrice = "";
    private string distance = "";

    private bool isCost100Selected = true;
    private bool isTripCostSelected = false;
    private bool isFuelAmountSelected = false;
    private bool isRoundTrip = false;

    public MainWindow()
    {
        InitializeComponent();
        DataContext = this;
    }

    // Данные автомобиля

    public string CarName
    {
        get { return carName; }
        set
        {
            carName = value;
            CalculateResult();
        }
    }

    public string FuelConsumption
    {
        get { return fuelConsumption; }
        set
        {
            fuelConsumption = value;
            CalculateResult();
        }
    }

    public string FuelPrice
    {
        get { return fuelPrice; }
        set
        {
            fuelPrice = value;
            CalculateResult();
        }
    }

    public string Distance
    {
        get { return distance; }
        set
        {
            distance = value;
            CalculateResult();
        }
    }

    // Выбор операции

    public bool IsCost100Selected
    {
        get { return isCost100Selected; }
        set
        {
            isCost100Selected = value;
            CalculateResult();
        }
    }

    public bool IsTripCostSelected
    {
        get { return isTripCostSelected; }
        set
        {
            isTripCostSelected = value;
            CalculateResult();
        }
    }

    public bool IsFuelAmountSelected
    {
        get { return isFuelAmountSelected; }
        set
        {
            isFuelAmountSelected = value;
            CalculateResult();
        }
    }

    public bool IsRoundTrip
    {
        get { return isRoundTrip; }
        set
        {
            isRoundTrip = value;
            CalculateResult();
        }
    }

    // Очистка полей

    private void Clear_Click(object? sender, RoutedEventArgs e)
    {
        CarName = "";
        FuelConsumption = "";
        FuelPrice = "";
        Distance = "";

        IsCost100Selected = true;
        IsTripCostSelected = false;
        IsFuelAmountSelected = false;
        IsRoundTrip = false;

        ResultText.Text = "Введите исходные данные.";
    }

    // Выход из программы

    private void Exit_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }

    // Расчёт результата

    private void CalculateResult()
    {
        if (string.IsNullOrWhiteSpace(carName))
        {
            ResultText.Text = "Введите марку автомобиля.";
            return;
        }

        if (!double.TryParse(fuelConsumption, out double consumption)
            || consumption <= 0)
        {
            ResultText.Text = "Введите правильный расход топлива.";
            return;
        }

        if (!double.TryParse(fuelPrice, out double price)
            || price <= 0)
        {
            ResultText.Text = "Введите правильную цену топлива.";
            return;
        }

        if (!double.TryParse(distance, out double tripDistance)
            || tripDistance <= 0)
        {
            ResultText.Text = "Введите правильное расстояние.";
            return;
        }

        if (isRoundTrip)
        {
            tripDistance = tripDistance * 2;
        }

        double result;

        if (isCost100Selected)
        {
            result = consumption * price;

            ResultText.Text =
                $"Автомобиль: {carName}\n" +
                $"Стоимость 100 км: {result:F2} руб.";
        }
        else if (isTripCostSelected)
        {
            result = consumption * tripDistance / 100 * price;

            ResultText.Text =
                $"Автомобиль: {carName}\n" +
                $"Стоимость поездки: {result:F2} руб.";
        }
        else if (isFuelAmountSelected)
        {
            result = consumption * tripDistance / 100;

            ResultText.Text =
                $"Автомобиль: {carName}\n" +
                $"Необходимый объём топлива: {result:F2} л.";
        }
    }
}
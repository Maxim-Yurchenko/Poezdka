using Avalonia.Controls;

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

    private void CalculateResult()
    {
        if (string.IsNullOrWhiteSpace(carName))
        {
            ResultText.Text = "Введите марку автомобиля.";
            return;
        }

        if (!double.TryParse(fuelConsumption, out double consumption)
            || !(consumption > 0))
        {
            return;
        }

        if (!double.TryParse(fuelPrice, out double price)
            || !(price > 0))
        {
            return;
        }

        if (!double.TryParse(distance, out double tripDistance)
            || !(tripDistance > 0))
        {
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
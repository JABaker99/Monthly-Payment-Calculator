namespace BakerPaymentCalculatorP1.Models;

public class CarPaymentModel
{


    public decimal PurchasePrice { get; set; } = 0;

    public double InterestRate { get; set; } = 0;

    public int Years { get; set; } = 0;

    public decimal MonthlyPayment { get; set; } = 0;

    public void CalculateMonthlyPayment()
    {
        MonthlyPayment = 0.00m;
        Console.WriteLine("Calculating Monthly Payment");

    }
}
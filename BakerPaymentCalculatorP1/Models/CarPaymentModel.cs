using System.ComponentModel.DataAnnotations;

namespace BakerPaymentCalculatorP1.Models;

public class CarPaymentModel
{

    [Required(ErrorMessage = "Purchase Price is required")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
    public decimal PurchasePrice { get; set; } = 0;

    [Required(ErrorMessage = "Interest Rate is required")]
    [Range(0.01, 19.99, ErrorMessage = "Rate must be above 0 and below 20")]
    public double InterestRate { get; set; } = 0;

    [Required(ErrorMessage = "Number of Years is required")]
    [Range(1, 7, ErrorMessage = "Number of years must be between 1 and 7")]
    public int Years { get; set; } = 0;

    public decimal MonthlyPayment { get; set; } = 0;

    public void CalculateMonthlyPayment()
    {
        MonthlyPayment = 0.00m;
        Console.WriteLine("Calculating Monthly Payment");

    }
}
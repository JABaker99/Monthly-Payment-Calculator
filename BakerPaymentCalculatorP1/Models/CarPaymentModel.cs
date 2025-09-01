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
        double monthlyRate = (InterestRate / 100) / 12;
        int months = Years * 12;

        if (monthlyRate == 0)
        {
            MonthlyPayment = PurchasePrice / months;
        }
        else
        {
            MonthlyPayment = PurchasePrice * (decimal)(monthlyRate / (1 - Math.Pow(1 + monthlyRate, -months)));
        }
    }
}
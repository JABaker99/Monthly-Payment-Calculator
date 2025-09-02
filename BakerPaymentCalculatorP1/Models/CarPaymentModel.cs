using System.ComponentModel.DataAnnotations;

// Models/CarPaymentModel.cs
// Author: Jacob Baker
// Date Started: 08/31/2025
namespace BakerPaymentCalculatorP1.Models;

/// <summary>
/// This is the model for the car payment calculator. It includes
/// properties for purchase price, interest rate, number of years,
/// and monthly payment. It also includes validation attributes.
/// </summary>
public class CarPaymentModel
{
    private const double PercentDivisor = 100.0;
    private const int MonthsPerYear = 12;

    /// <summary>
    /// Gets or sets the purchase price.
    /// </summary>
    /// <value>
    /// The purchase price. Range is between 0.01 and above
    /// </value>
    [Required(ErrorMessage = "Purchase Price is required")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
    public decimal PurchasePrice { get; set; } = 0;

    /// <summary>
    /// Gets or sets the interest rate.
    /// </summary>
    /// <value>
    /// The interest rate. Range is between 0.01 and 19.99
    /// </value>
    [Required(ErrorMessage = "Interest Rate is required")]
    [Range(0.01, 19.99, ErrorMessage = "Rate must be above 0 and below 20")]
    public double InterestRate { get; set; } = 0;

    /// <summary>
    /// Gets or sets the years.
    /// </summary>
    /// <value>
    /// The years. Range is between 1 and 7.
    /// </value>
    [Required(ErrorMessage = "Number of Years is required")]
    [Range(1, 7, ErrorMessage = "Number of years must be between 1 and 7")]
    public int Years { get; set; } = 0;

    /// <summary>
    /// Gets or sets the monthly payment.
    /// </summary>
    /// <value>
    /// The monthly payment.
    /// </value>
    public decimal MonthlyPayment { get; set; } = 0;

    /// <summary>
    /// Calculates the monthly payment. Then sets the MonthlyPayment property.
    /// </summary>
    public void CalculateMonthlyPayment()
    {
        double monthlyRate = (InterestRate / PercentDivisor) / MonthsPerYear;
        int months = Years * MonthsPerYear;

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
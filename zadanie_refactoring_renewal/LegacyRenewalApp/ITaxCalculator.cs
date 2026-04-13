namespace LegacyRenewalApp;

public interface ITaxCalculator
{
    decimal Calculate(decimal amount, string country);
}

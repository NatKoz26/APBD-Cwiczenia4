using System;
namespace LegacyRenewalApp;
public class RenewalValidator
{
    public void Validate(int custormerId, string planCode, int seatCount,string payment)
    {
        if (custormerId <= 0)
        {
            throw new ArgumentException("Customer id can not be a negative number");

        }
        if (string.IsNullOrWhiteSpace(planCode))
        {
            throw new ArgumentException("Plan Code is required");
        }
        if (seatCount <= 0)
        {
            throw new ArgumentException("Seat count can not be a negative number");

        }
        if (string.IsNullOrWhiteSpace(payment))
        {
            throw new ArgumentException("Payment method is required");
        }
    }
}
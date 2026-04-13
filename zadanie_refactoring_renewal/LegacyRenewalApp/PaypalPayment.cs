namespace LegacyRenewalApp;

class PaypalPayment : IPaymentFee
{
    public bool Supports(string method) => method == "PAYPAL";

    public decimal Calculate(decimal amount, ref string notes)
    {
        notes += "paypal fee; ";
        return amount * 0.035m;
    }
}
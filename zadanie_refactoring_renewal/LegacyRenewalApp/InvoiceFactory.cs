public class InvoiceFactory : IInvoiceFactory
{
    public RenewalInvoice Create(
        Customer customer,
        string planCode,
        string paymentMethod,
        int seatCount,
        decimal baseAmount,
        decimal discount,
        decimal supportFee,
        decimal paymentFee,
        decimal taxAmount,
        decimal finalAmount,
        string notes)
    {
        return new RenewalInvoice
        {
            InvoiceNumber = $"INV-{DateTime.UtcNow:yyyyMMdd}-{customer.Id}-{planCode}",
            CustomerName = customer.FullName,
            PlanCode = planCode,
            PaymentMethod = paymentMethod,
            SeatCount = seatCount,
            BaseAmount = Round(baseAmount),
            DiscountAmount = Round(discount),
            SupportFee = Round(supportFee),
            PaymentFee = Round(paymentFee),
            TaxAmount = Round(taxAmount),
            FinalAmount = Round(finalAmount),
            Notes = notes.Trim(),
            GeneratedAt = DateTime.UtcNow
        };
    }

    private decimal Round(decimal value)
        => Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
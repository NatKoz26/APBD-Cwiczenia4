namespace LegacyRenewalApp;

public class SupportFeeCalculator : ISupportFeeCalculator
{
    public decimal Calculate(string planCode, bool includeSupport, ref string notes)
    {
        if (!includeSupport) return 0;

        decimal fee = planCode switch
        {
            "START" => 250m,
            "PRO" => 400m,
            "ENTERPRISE" => 700m,
            _ => 0
        };

        notes += "premium support included; ";
        return fee;
    }
}
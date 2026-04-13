namespace LegacyRenewalApp;
public interface ISupportFeeCalculator
{
    decimal Calculate(string planCode, bool includeSupport, ref string notes);
}
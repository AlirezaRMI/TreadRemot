namespace Domain.Enumes;

public class SymbolDetails
{
    public string SymbolName { get; set; } = string.Empty;
    public double LotSize { get; set; }
    public string AccountCurrency { get; set; } = string.Empty;
    public string QuoteCurrency { get; set; } = string.Empty;
    public double PipSize { get; set; }
    public double StepVolume { get; set; }
    public double QuoteToAccountRate { get; set; }
    public string BaseCurrency { get; set; } = string.Empty;       
    public double ContractSize { get; set; } = 100000;
}
namespace Domain.Enumes;

public record AccountInfo
{
    public long AccountId { get; init; }
    public string BrokerName { get; init; } = string.Empty;
    public double Balance { get; init; }
    public double Equity { get; init; }
    public double FreeMargin { get; init; }
}
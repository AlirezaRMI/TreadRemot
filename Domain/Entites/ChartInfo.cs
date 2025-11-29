using Domain.Enumes;

namespace Domain.Entites;

public record ChartInfo
{
    public SymbolInfo Symbol { get; init; }
}
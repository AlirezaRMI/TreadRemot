using Domain.Enumes;

namespace Domain.Entites;

public record TradeRequest(
    SymbolDetails Symbol,
    ActionKind Action,
    double PositionSizeLots,
    double StopLossPrice,
    double TakeProfitPrice,
    string Comment = ""
);
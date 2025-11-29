namespace Domain.Entites;

public record TradeExecutionResult
{
    public bool IsSuccess { get; }
    public OrderId? OrderId { get; }
    public string? Note { get; }
    public string? Error { get; }

    private TradeExecutionResult(bool isSuccess, OrderId? orderId, string? note, string? error)
    {
        IsSuccess = isSuccess;
        OrderId = orderId;
        Note = note;
        Error = error;
    }

    public static TradeExecutionResult Success(OrderId orderId, string? note = "Executed successfully.")
        => new(true, orderId, note, null);

    public static TradeExecutionResult Failure(string error)
        => new(false, null, null, error);
}
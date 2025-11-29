using Domain.Entites;
using Domain.Enumes;

namespace Application.Services.Interfaces;

public interface IMt4Service
{
    Task<TradeExecutionResult> OpenTradeAsync(TradeRequest request);
    Task<AccountInfo> GetAccountInfoAsync();
    Task<SymbolDetails> GetSymbolInfoAsync(string symbolName);
    Task<string> GetChartSymbolAsync(); 
}
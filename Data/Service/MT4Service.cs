using Application.Services.Interfaces;
using Data.Helpers;
using Domain.Entites;
using Domain.Enumes;
using Microsoft.Extensions.Logging;

namespace Data.Service;

public class Mt4Service(MetaTraderPipeClient pipe, ILogger<Mt4Service> logger) : IMt4Service
{
    public async Task<TradeExecutionResult> OpenTradeAsync(TradeRequest request)
    {
        pipe.Connect();
        var actionStr = request.Action == ActionKind.Buy ? "BUY" : "SELL";
        var cmd = $"{actionStr},{request.Symbol.SymbolName},{request.PositionSizeLots},{request.StopLossPrice},{request.TakeProfitPrice},{request.Comment}";
        var response = await pipe.SendCommandAsync(cmd);

        if (!response.StartsWith("SUCCESS,")) return TradeExecutionResult.Failure(response);
        var id = long.Parse(response.Split(',')[1]);
        return TradeExecutionResult.Success(new OrderId(id));
    }

    public async Task<AccountInfo> GetAccountInfoAsync()
    {
        pipe.Connect();
        var response = await pipe.SendCommandAsync("GET_ACCOUNT_INFO");
        if (response.StartsWith("ERROR")) throw new Exception(response);

        var p = response.Split(',');
        return new AccountInfo
        {
            AccountId = long.Parse(p[0]),
            BrokerName = p[1],
            Balance = double.Parse(p[2]),
            Equity = double.Parse(p[3]),
            FreeMargin = double.Parse(p[4])
        };
    }

    public async Task<SymbolDetails> GetSymbolInfoAsync(string symbolName)
    {
        pipe.Connect();
        var response = await pipe.SendCommandAsync($"GET_SYMBOL_INFO,{symbolName}");
        if (response.StartsWith("ERROR")) throw new Exception(response);

        var p = response.Split(',');
        return new SymbolDetails
        {
            SymbolName = symbolName,
            LotSize = double.Parse(p[0]),
            AccountCurrency = p[1],
            QuoteCurrency = p[2],
            PipSize = double.Parse(p[3]),
            StepVolume = double.Parse(p[4]),
            QuoteToAccountRate = double.Parse(p[5])
        };
    }

    public async Task<string> GetChartSymbolAsync()
    {
        pipe.Connect();
        var response = await pipe.SendCommandAsync("GET_CHART_SYMBOL");
        if (response.StartsWith("ERROR")) throw new Exception(response);
        return response;
    }
}
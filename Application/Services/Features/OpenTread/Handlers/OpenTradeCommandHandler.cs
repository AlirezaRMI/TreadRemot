using Application.Services.Interfaces;
using Application.Services.Features.OpenTread.Commands;
using Domain.Entites;
using Domain.Enumes;
using MediatR;

namespace Application.Services.Features.OpenTread.Handlers
{
    public class OpenTradeCommandHandler(IMt4Service service) : IRequestHandler<OpenTradeCommand, TradeExecutionResult>
    {
        private readonly IMt4Service _service = service ?? throw new ArgumentNullException(nameof(service));

        public async Task<TradeExecutionResult> Handle(OpenTradeCommand request, CancellationToken ct)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));

            var symbolDetails = await _service.GetSymbolInfoAsync(request.SymbolName);
            
            var stepVol = symbolDetails?.StepVolume ?? 0.0;
            if (stepVol <= 0.0)
                stepVol = 0.01;
            
            var quotient = Math.Round(request.Lots / stepVol);
            if (Math.Abs(quotient * stepVol - request.Lots) > 1e-8)
            {
                return TradeExecutionResult.Failure($"Lots must be a multiple of StepVolume ({stepVol})");
            }
            
            var actionNormalized = (request.Action ?? string.Empty).Trim().ToUpperInvariant();
            var action = actionNormalized switch
            {
                "BUY" => ActionKind.Buy,
                "SELL" => ActionKind.Sell,
                _ => (ActionKind?)null
            };

            if (action == null)
                return TradeExecutionResult.Failure("Invalid action. Use BUY or SELL.");
            
            var sl = request.StopLoss <= 0 ? 0 : request.StopLoss;
            var tp = request.TakeProfit <= 0 ? 0 : request.TakeProfit;

            var tradeRequest = new TradeRequest(symbolDetails, action.Value, request.Lots, sl, tp, request.Comment ?? string.Empty);

            try
            {
                var result = await _service.OpenTradeAsync(tradeRequest);
                return result;
            }
            catch (Exception ex)
            {
                return TradeExecutionResult.Failure("Exception when opening trade: " + ex.Message);
            }
        }
    }
}

using Application.Services.Features.GetAccountInfo.Queries;
using Application.Services.Features.GetChartSymbolQuery.Queries;
using Application.Services.Features.GetSymbolInfo.Queries;
using Application.Services.Features.OpenTread.Commands;
using Domain.Enumes;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers
{
    public class TradeController(IMediator mediator) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var model = await LoadDataAsync(null);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Index(TradeViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Symbol))
            {
                TempData["Error"] = "سمبل بارگذاری نشد!";
            }
            else if (model.Action != "BUY" && model.Action != "SELL")
            {
                TempData["Error"] = "جهت معامله نامعتبر است!";
            }
            else
            {
                var cmd = new OpenTradeCommand(
                    model.Symbol,
                    model.Action,
                    model.Lots,
                    model.StopLoss > 0 ? model.StopLoss : 0,
                    model.TakeProfit > 0 ? model.TakeProfit : 0,
                    model.Comment ?? "TreadRemot");

                var result = await mediator.Send(cmd);

                if (result.IsSuccess)
                    TempData["Success"] = $"معامله باز شد! تیکت: {result.OrderId?.Value}";
                else
                    TempData["Error"] = $"خطا: {result.Error}";
            }

            model = await LoadDataAsync(model.Symbol);
            return View(model);
        }

        private async Task<TradeViewModel> LoadDataAsync(string? symbolOverride)
        {
            var account = await mediator.Send(new GetAccountInfoQuery());
            var currentSymbol = symbolOverride ?? await mediator.Send(new GetChartSymbolQuery());
            SymbolDetails? symbolInfo = null;

            if (!string.IsNullOrWhiteSpace(currentSymbol))
            {
                symbolInfo = await mediator.Send(new GetSymbolInfoQuery(currentSymbol));
            }

            return new TradeViewModel
            {
                Account = account,
                Symbol = currentSymbol ?? "Unknown",
                SymbolInfo = symbolInfo,
                Action = "BUY",
                Lots = 0.01,
                StopLoss = 0,
                TakeProfit = 0,
                Comment = "TreadRemot"
            };
        }
    }

    public class TradeViewModel
    {
        public string Symbol { get; set; } = "";
        public string Action { get; set; } = "BUY";
        public double Lots { get; set; } = 0.01;
        public double StopLoss { get; set; }
        public double TakeProfit { get; set; }
        public string? Comment { get; set; }

        public AccountInfo? Account { get; set; }
        public SymbolDetails? SymbolInfo { get; set; }

        public string BaseCurrency => SymbolInfo?.BaseCurrency ?? "N/A";
        public string QuoteCurrency => SymbolInfo?.QuoteCurrency ?? "N/A";
        public double ContractSize => SymbolInfo?.ContractSize ?? 100_000;
    }
}
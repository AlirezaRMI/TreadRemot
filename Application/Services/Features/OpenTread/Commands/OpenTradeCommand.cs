using System.ComponentModel.DataAnnotations;
using Domain.Entites;
using MediatR;

namespace Application.Services.Features.OpenTread.Commands;

public sealed record OpenTradeCommand(
    string SymbolName,

    [Required(ErrorMessage = "Action is required")]
    [RegularExpression("BUY|SELL", ErrorMessage = "Action must be BUY or SELL")]
    string Action,

    [Range(0.01, 1000, ErrorMessage = "Lots must be between 0.01 and 1000")]
    double Lots,

    double StopLoss = 0,
    double TakeProfit = 0,
    string Comment = ""
) : IRequest<TradeExecutionResult>;
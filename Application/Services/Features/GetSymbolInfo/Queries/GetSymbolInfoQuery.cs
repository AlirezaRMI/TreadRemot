using Domain.Enumes;
using MediatR;

namespace Application.Services.Features.GetSymbolInfo.Queries;

public sealed record GetSymbolInfoQuery(string SymbolName) : IRequest<SymbolDetails>;
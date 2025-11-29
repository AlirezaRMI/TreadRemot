using Application.Services.Features.GetSymbolInfo.Queries;
using Application.Services.Interfaces;
using Domain.Enumes;
using MediatR;

namespace Application.Services.Features.GetSymbolInfo.Handlers;

public class GetSymbolInfoQueryHandler(IMt4Service service) : IRequestHandler<GetSymbolInfoQuery, SymbolDetails>
{

    public Task<SymbolDetails> Handle(GetSymbolInfoQuery request, CancellationToken ct)
        => service.GetSymbolInfoAsync(request.SymbolName);
}
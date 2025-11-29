using Application.Services.Interfaces;
using MediatR;

namespace Application.Services.Features.GetChartSymbolQuery.Handlers;

public class GetChartSymbolQueryHandler(IMt4Service service) : IRequestHandler<Queries.GetChartSymbolQuery, string>
{
    public Task<string> Handle(Queries.GetChartSymbolQuery request, CancellationToken ct)
        => service.GetChartSymbolAsync();
}
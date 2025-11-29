using MediatR;

namespace Application.Services.Features.GetChartSymbolQuery.Queries;

public sealed record GetChartSymbolQuery : IRequest<string>;
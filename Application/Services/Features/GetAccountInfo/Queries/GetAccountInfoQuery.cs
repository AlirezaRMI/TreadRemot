using Domain.Enumes;
using MediatR;

namespace Application.Services.Features.GetAccountInfo.Queries;

public sealed record GetAccountInfoQuery : IRequest<AccountInfo>;
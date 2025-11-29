using Application.Services.Features.GetAccountInfo.Queries;
using Application.Services.Interfaces;
using Domain.Enumes;
using MediatR;

namespace Application.Services.Features.GetAccountInfo.Handlers;

public class GetAccountInfoQueryHandler(IMt4Service service) : IRequestHandler<GetAccountInfoQuery, AccountInfo>
{
    public Task<AccountInfo> Handle(GetAccountInfoQuery request, CancellationToken ct)
        => service.GetAccountInfoAsync();
}
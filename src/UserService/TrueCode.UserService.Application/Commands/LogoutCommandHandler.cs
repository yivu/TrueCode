using MediatR;
using TrueCode.UserService.Domain.Interfaces;

namespace TrueCode.UserService.Application.Commands;

public sealed class LogoutCommandHandler(IJwtTokenService jwtTokenService)
{
    public Task Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        jwtTokenService.RevokeToken(request.Token);
        return Task.CompletedTask;
    }
}

using MediatR;
using TrueCode.UserService.Domain.Interfaces;

namespace TrueCode.UserService.Application.Commands;

public sealed class LogoutCommandHandler(IJwtTokenService jwtTokenService)
    : IRequestHandler<LogoutCommand>
{
    public Task Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        return jwtTokenService.RevokeTokenAsync(request.Token, cancellationToken);
    }
}

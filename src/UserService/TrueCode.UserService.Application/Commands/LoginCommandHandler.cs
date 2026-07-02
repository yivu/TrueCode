using MediatR;
using TrueCode.UserService.Application.DTOs;
using TrueCode.UserService.Domain.Exceptions;
using TrueCode.UserService.Domain.Interfaces;

namespace TrueCode.UserService.Application.Commands;

public sealed class LoginCommandHandler(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IJwtTokenService jwtTokenService) : IRequestHandler<LoginCommand, AuthResponse>
{
    public async Task<AuthResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.FindByNameAsync(request.Name, cancellationToken)
            ?? throw new UserNotFoundException(request.Name);

        if (!passwordHasher.Verify(request.Password, user.Password))
            throw new InvalidCredentialsException();

        var token = jwtTokenService.GenerateToken(user.Id, user.Name);
        return new AuthResponse(token);
    }
}

using MediatR;
using TrueCode.UserService.Application.DTOs;
using TrueCode.UserService.Domain.Entities;
using TrueCode.UserService.Domain.Exceptions;
using TrueCode.UserService.Domain.Interfaces;

namespace TrueCode.UserService.Application.Commands;

public sealed class RegisterCommandHandler(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IJwtTokenService jwtTokenService) : IRequestHandler<RegisterCommand, AuthResponse>
{
    public async Task<AuthResponse> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        if (await userRepository.ExistsByNameAsync(request.Name, cancellationToken))
            throw new UserAlreadyExistsException(request.Name);

        var user = new User
        {
            Name = request.Name,
            Password = passwordHasher.Hash(request.Password)
        };

        await userRepository.AddAsync(user, cancellationToken);

        var token = jwtTokenService.GenerateToken(user.Id, user.Name);
        return new AuthResponse(token);
    }
}

using MediatR;

namespace TrueCode.UserService.Application.Commands;

public record LogoutCommand(string Token) : IRequest;

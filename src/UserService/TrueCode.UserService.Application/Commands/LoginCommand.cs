using MediatR;
using TrueCode.UserService.Application.DTOs;

namespace TrueCode.UserService.Application.Commands;

public record LoginCommand(string Name, string Password) : IRequest<AuthResponse>;

using MediatR;
using TrueCode.UserService.Application.DTOs;

namespace TrueCode.UserService.Application.Commands;

public record RegisterCommand(string Name, string Password) : IRequest<AuthResponse>;

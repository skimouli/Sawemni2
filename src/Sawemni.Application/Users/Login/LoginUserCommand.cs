using Sawemni.Application.Abstractions.Messaging;

namespace Sawemni.Application.Users.Login;

public sealed record LoginUserCommand(string Email, string Password) : ICommand<string>;

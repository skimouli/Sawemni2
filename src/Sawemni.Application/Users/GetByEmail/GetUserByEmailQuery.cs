using Sawemni.Application.Abstractions.Messaging;

namespace Sawemni.Application.Users.GetByEmail;

public sealed record GetUserByEmailQuery(string Email) : IQuery<GetUserByEmailResponse>;

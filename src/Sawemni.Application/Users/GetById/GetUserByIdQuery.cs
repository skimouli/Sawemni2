using Sawemni.Application.Abstractions.Messaging;

namespace Sawemni.Application.Users.GetById;

public sealed record GetUserByIdQuery(Guid UserId) : IQuery<GetUserByIdResponse>;

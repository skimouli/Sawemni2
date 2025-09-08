using Domain.Users;
using Sawemni.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Sawemni.Application.Abstractions.Authentication;
using Sawemni.Application.Abstractions.Data;
using Sawemni.Application.Abstractions.Messaging;
using SharedKernel;

namespace Sawemni.Application.Users.Register;

internal sealed class RegisterUserCommandHandler(IApplicationDbContext context, IPasswordHasher passwordHasher)
    : ICommandHandler<RegisterUserCommand, Guid>
{
    public async Task<Result<Guid>> Handle(RegisterUserCommand command, CancellationToken cancellationToken)
    {
        if (await context.Users.AnyAsync(u => u.Email == command.Email, cancellationToken))
        {
            return Result.Failure<Guid>(UserErrors.EmailNotUnique);
        }

        var user = User.Create(command.Email, command.FirstName, command.LastName,
            passwordHasher.Hash(command.Password));

        user.Raise(new UserRegisteredDomainEvent(user.Id));

        context.Users.Add(user);

        await context.SaveChangesAsync(cancellationToken);

        return user.Id;
    }
}

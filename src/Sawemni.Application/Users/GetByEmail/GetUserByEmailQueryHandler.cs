using Domain.Users;
using Sawemni.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Sawemni.Application.Abstractions.Authentication;
using Sawemni.Application.Abstractions.Data;
using Sawemni.Application.Abstractions.Messaging;
using SharedKernel;

namespace Sawemni.Application.Users.GetByEmail;

internal sealed class GetUserByEmailQueryHandler(IApplicationDbContext context, IUserContext userContext)
    : IQueryHandler<GetUserByEmailQuery, GetUserByEmailResponse>
{
    public async Task<Result<GetUserByEmailResponse>> Handle(GetUserByEmailQuery query, CancellationToken cancellationToken)
    {
        GetUserByEmailResponse? user = await context.Users
            .Where(u => u.Email == query.Email)
            .Select(u => new GetUserByEmailResponse
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Email = u.Email
            })
            .SingleOrDefaultAsync(cancellationToken);

        if (user is null)
        {
            return Result.Failure<GetUserByEmailResponse>(UserErrors.NotFoundByEmail);
        }

        if (user.Id != userContext.UserId)
        {
            return Result.Failure<GetUserByEmailResponse>(UserErrors.Unauthorized());
        }

        return user;
    }
}

using Domain.Users;
using Sawemni.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Sawemni.Application.Abstractions.Authentication;
using Sawemni.Application.Abstractions.Data;
using Sawemni.Application.Abstractions.Messaging;
using SharedKernel;

namespace Sawemni.Application.Users.GetById;

internal sealed class GetUserByIdQueryHandler(IApplicationDbContext context, IUserContext userContext)
    : IQueryHandler<GetUserByIdQuery, GetUserByIdResponse>
{
    public async Task<Result<GetUserByIdResponse>> Handle(GetUserByIdQuery query, CancellationToken cancellationToken)
    {
        if (query.UserId != userContext.UserId)
        {
            return Result.Failure<GetUserByIdResponse>(UserErrors.Unauthorized());
        }

        GetUserByIdResponse? user = await context.Users
            .Where(u => u.Id == query.UserId)
            .Select(u => new GetUserByIdResponse
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Email = u.Email
            })
            .SingleOrDefaultAsync(cancellationToken);

        if (user is null)
        {
            return Result.Failure<GetUserByIdResponse>(UserErrors.NotFound(query.UserId));
        }

        return user;
    }
}

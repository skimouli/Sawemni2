using Sawemni.Domain.Users;

namespace Sawemni.Application.Abstractions.Authentication;

public interface ITokenProvider
{
    string Create(User user);
}

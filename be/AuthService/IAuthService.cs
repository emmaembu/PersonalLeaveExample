using PersonalLeave.DataAccess;
using PersonalLeave.Models;

namespace PersonalLeaveApp.AuthService
{
    public interface IAuthService
    {
        Task<LoginResponse?> LoginAsync(LoginRequest request);
    }
}

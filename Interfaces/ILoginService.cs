using Models;
using Models.Logins;

namespace Interfaces
{
    public interface ILoginService
    {
        Task<Result<string, int>> GenerarTokenLogin(Login login);
    }
}

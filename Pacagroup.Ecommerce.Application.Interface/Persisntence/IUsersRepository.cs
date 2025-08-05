using Pacagroup.Ecommerce.Domain.Entities;

namespace Pacagroup.Ecommerce.Application.Interface.Persisntence
{
    public interface IUsersRepository
    {
        Task<User?> Authenticate(string userName, string password);
    }
}

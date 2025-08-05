using Pacagroup.Ecommerce.Domain.Entities;

namespace Pacagroup.Ecommerce.Application.Interface.Persisntence
{
    public interface ICategoriesRepository
    {
        Task<IEnumerable<Category>> GetAllAsync();
    }
}

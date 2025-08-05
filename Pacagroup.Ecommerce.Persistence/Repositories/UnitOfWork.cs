using Pacagroup.Ecommerce.Application.Interface.Persisntence;
using Pacagroup.Ecommerce.Persistence.Context;

namespace Pacagroup.Ecommerce.Persistence.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        public ICustomersRepository Customers { get; }
        public IUsersRepository Users { get; }
        public ICategoriesRepository Categories { get; }
        public IDiscountRepository Discounts { get; }

        private readonly ApplicationDBContext _context;

        public UnitOfWork(ICustomersRepository customers, IUsersRepository users, ICategoriesRepository categories, IDiscountRepository discounts, ApplicationDBContext context)
        {
            Customers = customers;
            Users = users;
            Categories = categories;
            Discounts = discounts;
            _context = context;
        }

        public async Task<int> Save(CancellationToken cancellationToken)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}

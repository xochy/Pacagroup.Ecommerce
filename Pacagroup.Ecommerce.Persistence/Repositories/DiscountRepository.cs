using Microsoft.EntityFrameworkCore;
using Pacagroup.Ecommerce.Application.Interface.Persisntence;
using Pacagroup.Ecommerce.Domain.Entities;
using Pacagroup.Ecommerce.Persistence.Context;

namespace Pacagroup.Ecommerce.Persistence.Repositories
{
    public class DiscountRepository : IDiscountRepository
    {
        protected readonly ApplicationDBContext _context;

        public DiscountRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<bool> InsertAsync(Discount entity)
        {
            _context.Add(entity);
            return await Task.FromResult(true);
        }

        public async Task<bool> UpdateAsync(Discount discount)
        {
            var existingEntity = await _context.Set<Discount>()
                .AsNoTracking()
                .SingleOrDefaultAsync(d => d.Id.Equals(discount.Id));

            if (existingEntity == null)
            {
                return await Task.FromResult(false);
            }

            existingEntity.Name = discount.Name;
            existingEntity.Description = discount.Description;
            existingEntity.Percent = discount.Percent;
            existingEntity.Status = discount.Status;

            _context.Update(existingEntity);
            return await Task.FromResult(true);
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var existingEntity = await _context.Set<Discount>()
                .AsNoTracking()
                .SingleOrDefaultAsync(d => d.Id.Equals(int.Parse(id)));

            if (existingEntity == null)
            {
                return await Task.FromResult(false);
            }

            _context.Remove(existingEntity);
            return await Task.FromResult(true);
        }

        public async Task<List<Discount>> GetAllAsync(CancellationToken cancellationToken)
        {
            return await _context.Set<Discount>()
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }

        public async Task<Discount> GetAsync(int id, CancellationToken cancellationToken)
        {
            return await _context.Set<Discount>()
                .AsNoTracking()
                .SingleOrDefaultAsync(d => d.Id.Equals(id), cancellationToken);
        }

        public Task<bool> ExistsAsync(string customerId)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Discount>> GetAllWithPaginationAsync(int pageNumber, int pageSize)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Discount>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<Discount?> GetAsync(string customerId)
        {
            throw new NotImplementedException();
        }

        public Task<int> CountAsync()
        {
            throw new NotImplementedException();
        }
    }
}

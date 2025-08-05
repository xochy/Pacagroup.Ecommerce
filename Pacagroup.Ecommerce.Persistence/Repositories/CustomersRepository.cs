using Dapper;
using Pacagroup.Ecommerce.Persistence.Context;
using Pacagroup.Ecommerce.Application.Interface.Persisntence;
using System.Data;
using Pacagroup.Ecommerce.Domain.Entities;

namespace Pacagroup.Ecommerce.Persistence.Repositories
{
    public class CustomersRepository : ICustomersRepository
    {
        private readonly DapperContext _context;

        public CustomersRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Customer>> GetAllAsync()
        {
            using var connection = _context.CreateConnection();
            var query = "CustomersList";

            var customers = await connection.QueryAsync<Customer>(query, commandType: CommandType.StoredProcedure);
            return customers;
        }

        public async Task<Customer?> GetAsync(string customerId)
        {
            using var connection = _context.CreateConnection();
            var query = "CustomersGetByID";

            var parameters = new DynamicParameters();
            parameters.Add("CustomerId", customerId);

            var customer = await connection.QuerySingleOrDefaultAsync<Customer>(query, parameters, commandType: CommandType.StoredProcedure);
            return customer;
        }

        public async Task<bool> InsertAsync(Customer customer)
        {
            using var connection = _context.CreateConnection();
            var query = "CustomersInsert";

            var parameters = new DynamicParameters();
            parameters.Add("CustomerId", customer.CustomerId);
            parameters.Add("CompanyName", customer.CompanyName);
            parameters.Add("ContactName", customer.ContactName);
            parameters.Add("ContactTitle", customer.ContactTitle);
            parameters.Add("Address", customer.Address);
            parameters.Add("City", customer.City);
            parameters.Add("Region", customer.Region);
            parameters.Add("PostalCode", customer.PostalCode);
            parameters.Add("Country", customer.Country);
            parameters.Add("Phone", customer.Phone);
            parameters.Add("Fax", customer.Fax);

            var result = await connection.ExecuteAsync(query, parameters, commandType: CommandType.StoredProcedure);
            return result > 0;
        }

        public async Task<bool> UpdateAsync(Customer customer)
        {
            using var connection = _context.CreateConnection();
            var query = "CustomersUpdate";

            var parameters = new DynamicParameters();
            parameters.Add("CustomerId", customer.CustomerId);
            parameters.Add("CompanyName", customer.CompanyName);
            parameters.Add("ContactName", customer.ContactName);
            parameters.Add("ContactTitle", customer.ContactTitle);
            parameters.Add("Address", customer.Address);
            parameters.Add("City", customer.City);
            parameters.Add("Region", customer.Region);
            parameters.Add("PostalCode", customer.PostalCode);
            parameters.Add("Country", customer.Country);
            parameters.Add("Phone", customer.Phone);
            parameters.Add("Fax", customer.Fax);

            var result = await connection.ExecuteAsync(query, parameters, commandType: CommandType.StoredProcedure);
            return result > 0;
        }

        public async Task<bool> DeleteAsync(string customerId)
        {
            using var connection = _context.CreateConnection();
            var query = "CustomersDelete";

            var parameters = new DynamicParameters();
            parameters.Add("CustomerId", customerId);

            var result = await connection.ExecuteAsync(query, parameters, commandType: CommandType.StoredProcedure);
            return result > 0;
        }

        public async Task<int> CountAsync()
        {
            using var connection = _context.CreateConnection();
            var query = "Select Count(*) from Customers";
            var count = await connection.ExecuteScalarAsync<int>(query, commandType: CommandType.Text);
            return count;
        }

        public Task<bool> ExistsAsync(string customerId)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Customer>> GetAllWithPaginationAsync(int pageNumber, int pageSize)
        {
            using var connection = _context.CreateConnection();
            var query = "CustomersListWithPagination";
            var parameters = new DynamicParameters();
            parameters.Add("PageNumber", pageNumber);
            parameters.Add("PageSize", pageSize);

            var customers = await connection.QueryAsync<Customer>(query, parameters, commandType: CommandType.StoredProcedure);
            return customers;
        }
    }
}

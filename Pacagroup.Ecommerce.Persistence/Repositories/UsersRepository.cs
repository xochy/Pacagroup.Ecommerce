using Dapper;
using Pacagroup.Ecommerce.Persistence.Context;
using Pacagroup.Ecommerce.Application.Interface.Persisntence;
using System.Data;
using Pacagroup.Ecommerce.Domain.Entities;

namespace Pacagroup.Ecommerce.Persistence.Repositories
{
    public class UsersRepository : IUsersRepository
    {
        private readonly DapperContext _context;

        public UsersRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<User?> Authenticate(string userName, string password)
        {
            using var connection = _context.CreateConnection();
            var query = "UsersGetByUserAndPassword";

            var parameters = new DynamicParameters();

            parameters.Add("UserName", userName);
            parameters.Add("Password", password);

            var user = await connection.QuerySingleOrDefaultAsync<User>(query, parameters, commandType: CommandType.StoredProcedure);
            return user;
        }
    }
}

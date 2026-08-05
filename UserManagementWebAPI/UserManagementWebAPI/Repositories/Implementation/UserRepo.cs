using UserManagementWebAPI.Data;
using UserManagementWebAPI.Entities;
using UserManagementWebAPI.Repositories.Interfaces;

namespace UserManagementWebAPI.Repositories.Implementation
{
    public class UserRepo : IUserRepo
    {
        private readonly ApplicationDbContext _context;

        public UserRepo(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task CreateUser(User user)
        {
           await _context.User.AddAsync(user);
           await _context.SaveChangesAsync();
        }

    }
}

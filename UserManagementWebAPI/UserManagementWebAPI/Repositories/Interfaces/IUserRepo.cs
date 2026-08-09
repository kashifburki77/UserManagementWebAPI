using UserManagementWebAPI.DTO_s;
using UserManagementWebAPI.Entities;

namespace UserManagementWebAPI.Repositories.Interfaces
{
    public interface IUserRepo
    {
        public Task CreateUser(User user);
        public Task<User> UpdateUser(User user);
        public Task<User> GetUserById(Guid UserId);
    }
}

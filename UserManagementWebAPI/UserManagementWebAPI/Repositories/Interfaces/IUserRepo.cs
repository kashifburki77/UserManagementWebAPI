using UserManagementWebAPI.Entities;

namespace UserManagementWebAPI.Repositories.Interfaces
{
    public interface IUserRepo
    {
        public Task CreateUser(User user);
    }
}

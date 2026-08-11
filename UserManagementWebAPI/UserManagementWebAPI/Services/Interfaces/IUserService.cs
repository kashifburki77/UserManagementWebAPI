using UserManagementWebAPI.DTO_s;
using UserManagementWebAPI.Entities;

namespace UserManagementWebAPI.Services.Interfaces
{
    public interface IUserService
    {
        public Task CreateUser(CreateUserDTO request);
        public Task<User> UpdateUser(Guid UserId, UpdateUserDTO dto);
        public Task<bool> DeleteUser(Guid UserId);
        public Task<List<User>> GetAllUser();
    }
}
 
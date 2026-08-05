using UserManagementWebAPI.DTO_s;

namespace UserManagementWebAPI.Services.Interfaces
{
    public interface IUserService
    {
        public Task CreateUser(CreateUserDTO request);
    }
}
 
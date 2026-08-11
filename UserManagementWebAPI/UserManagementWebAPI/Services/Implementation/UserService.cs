using AutoMapper;
using AutoMapper.Features;
using Microsoft.AspNetCore.Http.HttpResults;
using UserManagementWebAPI.DTO_s;
using UserManagementWebAPI.DTO_s.AutoMapper;
using UserManagementWebAPI.Entities;
using UserManagementWebAPI.Repositories.Implementation;
using UserManagementWebAPI.Repositories.Interfaces;
using UserManagementWebAPI.Services.Interfaces;

namespace UserManagementWebAPI.Services.Implementation
{
    public class UserService : IUserService
    {
        private readonly IUserRepo _userrepo;
        private readonly IPasswordEncrypter _ipasswordencrypter;

      
        public UserService(IUserRepo userrepo, IPasswordEncrypter ipasswordencrypter)
        {
            _userrepo = userrepo;
            _ipasswordencrypter = ipasswordencrypter;
        }
        public async Task CreateUser(CreateUserDTO request)
        {

            var user = request.Map();
           await _ipasswordencrypter.CreateHashandSalt(request.Password, out byte[] hash, out byte[] salt);
            user.PasswordHash = hash;
            user.PasswordSalt = salt; 
           await _userrepo.CreateUser(user);  
            
        }
      

       public async Task<User> UpdateUser(Guid UserId, UpdateUserDTO dto)
        {
             var user = await _userrepo.GetUserById(UserId);

             if (user == null)
             return null;

             user.FullName = dto.FullName;
             user.UserName = dto.UserName;
             user.Email = dto.Email;
             user.Address = dto.Address;
             user.Contact = dto.Contact;
         
             return await _userrepo.UpdateUser(user);

        }

        public async Task<bool> DeleteUser(Guid UserId)
        {
            return await _userrepo.DeleteUser(UserId);
        }

        public Task<List<User>> GetAllUser()
        {
          return _userrepo.GetAllUser();
        }
    }
}

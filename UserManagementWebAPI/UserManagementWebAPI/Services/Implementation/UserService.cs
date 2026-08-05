using AutoMapper;
using UserManagementWebAPI.DTO_s;
using UserManagementWebAPI.Entities;
using UserManagementWebAPI.Repositories.Implementation;
using UserManagementWebAPI.Repositories.Interfaces;
using UserManagementWebAPI.Services.Interfaces;

namespace UserManagementWebAPI.Services.Implementation
{
    public class UserService : IUserService
    {
        private readonly IUserRepo _userrepo;
        private readonly IMapper _mapper;
        public UserService(IUserRepo userrepo, IMapper mapper)
        {
            _userrepo = userrepo;
            _mapper = mapper;
        }
        public Task CreateUser(CreateUserDTO request)
        {

            var user = _mapper.Map<User>(request);
           return _userrepo.CreateUser(user);
            
        }
    }
}

using AutoMapper;
using UserManagementWebAPI.Entities;

namespace UserManagementWebAPI.DTO_s.AutoMapper
{
    public class MyAutomapper : Profile
    {
        public MyAutomapper()
        {
            CreateMap<CreateUserDTO, User>();
            CreateMap<User, CreateUserDTO>();
        }
    }
}

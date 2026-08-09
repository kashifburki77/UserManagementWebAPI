using UserManagementWebAPI.Entities;

namespace UserManagementWebAPI.DTO_s.AutoMapper
{
    public static class CreateUserDTOToUserMapper
    {
        public static User Map(this CreateUserDTO dto)
        {
              User user = new User
            {
                UserId = Guid.NewGuid(),
                FullName = dto.FullName,
                UserName = dto.UserName,
                Email = dto.Email,
                Address = dto.Address,
                Contact = dto.Contact,
            };
                return user;

        }
    }
}

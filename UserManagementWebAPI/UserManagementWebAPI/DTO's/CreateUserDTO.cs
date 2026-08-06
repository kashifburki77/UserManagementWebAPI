using Microsoft.AspNetCore.Antiforgery;
using System.ComponentModel.DataAnnotations;

namespace UserManagementWebAPI.DTO_s
{
    public record CreateUserDTO
    (
        string FullName,
        string UserName,
        string Email,
        string Password,
        string Address,
        string Contact
    );
    
}

namespace UserManagementWebAPI.DTO_s
{
      public record UpdateUserDTO
      (
           string? UserName,
           string? FullName,
           string? Email,
           string? Address,
           string? Contact
           
      );
}

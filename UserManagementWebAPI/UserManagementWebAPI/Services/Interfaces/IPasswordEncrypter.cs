namespace UserManagementWebAPI.Services.Interfaces
{
    public interface IPasswordEncrypter
    {
        public Task CreateHashandSalt(string Password, out byte [] Hash, out byte[] salt);
    }
}

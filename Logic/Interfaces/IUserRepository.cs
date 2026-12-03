using Logic.Models;

namespace Logic.Interfaces
{
    public interface IUserRepository
    {
        Task<bool> DoesUserExist(int userId);
        Task<User?> GetUserByUsernameAsync(string username);
        Task PostUserAsync(string username, string password, string email);
    }
}
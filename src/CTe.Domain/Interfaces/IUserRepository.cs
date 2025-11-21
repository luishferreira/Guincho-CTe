using CTe.Domain.Entities;

namespace CTe.Domain.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(int id);
        Task AddAsync(User user);
        Task<bool> UsernameExistsAsync(string username);
    }
}

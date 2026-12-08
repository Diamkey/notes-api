using Domain.Entities;

namespace Application.Repositories;

public interface IUserRepository
{
    Task<User?> FindByIdAsync(Guid id);
    Task<User?> FindByUsernameAsync(string username);
    Task AddAsync(User user);
}
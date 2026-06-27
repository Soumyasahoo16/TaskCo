namespace TaskCo.Infrastructure.Repositories;

using Microsoft.EntityFrameworkCore;
using TaskCo.Domain.Entities;
using TaskCo.Domain.Interfaces;
using TaskCo.Infrastructure.Data;

public sealed class UserRepository : IUserRepository
{
    private readonly TaskCoDbContext _dbContext;

    public UserRepository(TaskCoDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<User?> GetByEmailAsync(string email)
        => await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == email);

    public async Task<User?> GetByIdAsync(Guid id)
        => await _dbContext.Users.FindAsync(id);

    public async Task<bool> ExistsAsync(string email)
        => await _dbContext.Users.AnyAsync(u => u.Email == email);

    public async Task AddAsync(User user)
        => await _dbContext.Users.AddAsync(user);

    public async Task SaveChangesAsync()
        => await _dbContext.SaveChangesAsync();
}

using Guess.Data;
using Guess.Data.DTOs;
using Guess.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace User.API;

public interface IUserService
{
    Task<string> RegisterAsync(UserDto user);
    Task<(bool IsSuccess, int? UserId)> LoginAsync(UserDto user);
}

public class UserServiceImplementation : IUserService
{
    private readonly UserDbContext _db;
    public UserServiceImplementation(UserDbContext db) => _db = db;

    public async Task<string> RegisterAsync(UserDto user)
    {
        var hashed = BCrypt.Net.BCrypt.HashPassword(user.Password);
        _db.Users.Add(new Guess.Data.Models.User { Username = user.Username, PasswordHash = hashed,CreatedAt=DateTime.Now });
        await _db.SaveChangesAsync();
        return "User registered!";
    }

    public async Task<(bool IsSuccess, int? UserId)> LoginAsync(UserDto user)
    {
        var existing = await _db.Users.FirstOrDefaultAsync(u => u.Username == user.Username);
        if (existing != null && BCrypt.Net.BCrypt.Verify(user.Password, existing.PasswordHash))
            return (true, existing.Id);
        return (false, null);
    }
}


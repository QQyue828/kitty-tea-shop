using MilkTea.Data;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace MilkTea.Services;

public class UserService
{
    private readonly MilkTeaContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UserService(MilkTeaContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<Models.User?> GetCurrentUser()
    {
        var userId = await GetCurrentUserId();
        if (userId.HasValue)
        {
            return await GetUser(userId.Value);
        }
        return null;
    }

    public async Task<int?> GetCurrentUserId()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext == null)
            return null;

        var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim != null && int.TryParse(userIdClaim.Value, out var userId))
        {
            return userId;
        }
        return null;
    }

    public async Task<Models.User?> GetUser(int id)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<List<Models.User>> GetUsers(Models.UserRole? role = null)
    {
        var query = _context.Users.Where(u => u.IsActive).AsQueryable();
        
        if (role.HasValue)
            query = query.Where(u => u.Role == role.Value);
        
        return await query.ToListAsync();
    }

    public async Task AddUser(Models.User user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateUser(Models.User user)
    {
        _context.Users.Update(user);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteUser(int id)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
        if (user != null)
        {
            user.IsActive = false;
            await _context.SaveChangesAsync();
        }
    }

    public async Task AddPoints(int userId, int points)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user != null)
        {
            user.Points += points;
            UpdateMemberLevel(user);
            await _context.SaveChangesAsync();
        }
    }

    public void UpdateMemberLevel(Models.User user)
    {
        if (user.Points >= 5000)
            user.MemberLevel = Models.MemberLevel.Diamond;
        else if (user.Points >= 2000)
            user.MemberLevel = Models.MemberLevel.Gold;
        else if (user.Points >= 500)
            user.MemberLevel = Models.MemberLevel.Silver;
        else
            user.MemberLevel = Models.MemberLevel.Regular;
    }

    public async Task<List<Models.Favorite>> GetFavorites(int userId)
    {
        return await _context.Favorites.Where(f => f.UserId == userId).ToListAsync();
    }

    public async Task<bool> IsFavorite(int userId, int drinkId)
    {
        return await _context.Favorites.AnyAsync(f => f.UserId == userId && f.DrinkId == drinkId);
    }

    public async Task AddFavorite(int userId, int drinkId, string? preferredSugar = null, string? preferredTemperature = null)
    {
        if (!await IsFavorite(userId, drinkId))
        {
            _context.Favorites.Add(new Models.Favorite
            {
                UserId = userId,
                DrinkId = drinkId,
                PreferredSugar = preferredSugar,
                PreferredTemperature = preferredTemperature,
                CreatedAt = DateTime.Now
            });
            await _context.SaveChangesAsync();
        }
    }

    public async Task RemoveFavorite(int userId, int drinkId)
    {
        var favorite = await _context.Favorites.FirstOrDefaultAsync(f => f.UserId == userId && f.DrinkId == drinkId);
        if (favorite != null)
        {
            _context.Favorites.Remove(favorite);
            await _context.SaveChangesAsync();
        }
    }

    public decimal GetDiscount(Models.User user)
    {
        return user.MemberLevel switch
        {
            Models.MemberLevel.Diamond => 0.85m,
            Models.MemberLevel.Gold => 0.9m,
            Models.MemberLevel.Silver => 0.95m,
            _ => 1.0m
        };
    }

    public int GetPointsValue(int points) => points / 100;

    public async Task<Models.User?> AuthenticateByUsername(string username, string password)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Name == username && u.IsActive);
        
        if (user != null && BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
        {
            return user;
        }
        
        return null;
    }

    public async Task<bool> Register(string name, string phone, string password)
    {
        if (await _context.Users.AnyAsync(u => u.Name == name))
            return false;

        var user = new Models.User
        {
            Name = name,
            Phone = phone,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            Role = Models.UserRole.Customer,
            IsActive = true,
            Points = 0,
            MemberLevel = Models.MemberLevel.Regular,
            CreatedAt = DateTime.Now
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return true;
    }
}

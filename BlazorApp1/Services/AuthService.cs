using BlazorApp1.Data;
using BlazorApp1.Models;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp1.Services;

public class AuthService
{
    private readonly IDbContextFactory<CafmDbContext> _dbFactory;

    public AuthService(IDbContextFactory<CafmDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public UserAccount? CurrentUser { get; private set; }

    public bool IsAuthenticated => CurrentUser != null;

    public bool IsAdmin => CurrentUser != null && (CurrentUser.AccountProfile == "Admin" || CurrentUser.IntuitiveUserRole == "Admin");

    public bool IsResource => CurrentUser != null && (CurrentUser.AccountProfile == "Resource" || CurrentUser.IntuitiveUserRole == "Resource");

    public async Task<bool> Login(string loginName, string password)
    {
        using var context = await _dbFactory.CreateDbContextAsync();
        var user = await context.UserAccounts
            .FirstOrDefaultAsync(u => u.LoginName == loginName && u.Password == password);

        if (user != null && !user.AccountDisabled && !user.LockedOut)
        {
            CurrentUser = user;
            return true;
        }

        return false;
    }

    public void Logout()
    {
        CurrentUser = null;
    }
}

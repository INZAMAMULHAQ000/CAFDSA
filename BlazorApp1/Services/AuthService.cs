using BlazorApp1.Data;
using BlazorApp1.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.JSInterop;
using Microsoft.AspNetCore.Http;

namespace BlazorApp1.Services;

public class AuthService
{
    private readonly IDbContextFactory<CafmDbContext> _dbFactory;
    private readonly IJSRuntime _js;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AuthService(IDbContextFactory<CafmDbContext> dbFactory, IJSRuntime js, IHttpContextAccessor httpContextAccessor)
    {
        _dbFactory = dbFactory;
        _js = js;
        _httpContextAccessor = httpContextAccessor;
    }

    public UserAccount? CurrentUser { get; private set; }

    public bool IsAuthenticated => CurrentUser != null;

    public bool IsAdmin => IsAuthenticated && (CurrentUser!.AccountProfile == "Admin" || CurrentUser!.IntuitiveUserRole == "Admin");

    public bool IsResource => IsAuthenticated && (CurrentUser!.AccountProfile == "Resource" || CurrentUser!.IntuitiveUserRole == "Resource");

    /// <summary>Manager can create + approve + view Variation WOs.</summary>
    public bool IsManager => IsAuthenticated && (CurrentUser!.AccountProfile == "Manager" || CurrentUser!.IntuitiveUserRole == "Manager");

    /// <summary>Technician can only view Variation WOs — no financial field edits.</summary>
    public bool IsTechnician => IsAuthenticated && (CurrentUser!.AccountProfile == "Technician" || CurrentUser!.IntuitiveUserRole == "Technician");

    /// <summary>Can create CM Work Orders (Technician, Resource, Admin, or Manager).</summary>
    public bool CanCreateCM => IsAuthenticated && (IsTechnician || IsResource || IsAdmin || IsManager);

    /// <summary>Can manage CM Work Orders (Admin or Manager).</summary>
    public bool CanManageCM => IsAdmin || IsManager;

    /// <summary>Can create or edit Variation WOs (Admin or Manager).</summary>
    public bool CanManageVariations => IsAdmin || IsManager;

    /// <summary>Can approve quotes on Variation WOs (Admin or Manager).</summary>
    public bool CanApproveVariationQuote => IsAdmin || IsManager;

    /// <summary>Can edit financial fields (Quote Amount, Invoice, Payment). Technicians cannot.</summary>
    public bool CanEditVariationFinancials => IsAdmin || IsManager;

    private bool _isInitialized = false;

    public async Task EnsureInitializedAsync()
    {
        if (_isInitialized || CurrentUser != null) return;

        // Try Cookie FIRST (Synchronous Discovery, works during pre-render)
        try
        {
            var cookieUserId = _httpContextAccessor.HttpContext?.Request.Cookies["AuthUserID"];
            if (!string.IsNullOrEmpty(cookieUserId) && int.TryParse(cookieUserId, out int userId))
            {
                await LoadUser(userId);
            }
        }
        catch { /* Fallback to JS if HttpContext is not available yet */ }

        // Try LocalStorage SECOND (Interactive Only)
        if (CurrentUser == null)
        {
            try
            {
                var userIdStr = await _js.InvokeAsync<string>("localStorage.getItem", "AuthUserID");
                if (int.TryParse(userIdStr, out int userId))
                {
                    await LoadUser(userId);
                }
            }
            catch { /* Pre-render bypass */ }
        }

        _isInitialized = true;
    }

    private async Task LoadUser(int userId)
    {
        using var context = await _dbFactory.CreateDbContextAsync();
        var user = await context.UserAccounts.FirstOrDefaultAsync(u => u.UserID == userId);
        if (user != null && !user.AccountDisabled && !user.LockedOut)
        {
            CurrentUser = user;
        }
    }

    public async Task<bool> Login(string loginName, string password)
    {
        using var context = await _dbFactory.CreateDbContextAsync();
        var user = await context.UserAccounts
            .FirstOrDefaultAsync(u => u.LoginName == loginName && u.Password == password);

        if (user != null && !user.AccountDisabled && !user.LockedOut)
        {
            CurrentUser = user;
            // Set both for redundancy and new tab discovery
            try 
            { 
                 await _js.InvokeVoidAsync("eval", $"document.cookie = 'AuthUserID={user.UserID}; path=/; SameSite=Strict; max-age=86400;'");
                 await _js.InvokeVoidAsync("localStorage.setItem", "AuthUserID", user.UserID.ToString()); 
            } 
            catch { }
            return true;
        }

        return false;
    }

    public async Task Logout()
    {
        CurrentUser = null;
        try
        {
            // Clear both
            await _js.InvokeVoidAsync("eval", "document.cookie = 'AuthUserID=; path=/; expires=Thu, 01 Jan 1970 00:00:01 GMT;'");
            await _js.InvokeVoidAsync("localStorage.removeItem", "AuthUserID");
        }
        catch { }
    }
}

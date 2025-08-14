using Microsoft.AspNetCore.Http;

namespace RealTimePoll.Application.Services;

public class UserService
{
    private const string USER_ID_COOKIE = "RealTimePoll_UserId";
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string GetOrCreateUserId()
    {
        var context = _httpContextAccessor.HttpContext;
        if (context == null) return GenerateUserId();

        if (context.Request.Cookies.TryGetValue(USER_ID_COOKIE, out var existingUserId) 
            && !string.IsNullOrWhiteSpace(existingUserId))
        {
            return existingUserId;
        }

        var newUserId = GenerateUserId();
        SetUserIdCookie(newUserId);
        return newUserId;
    }

    public void SetUserIdCookie(string userId)
    {
        var context = _httpContextAccessor.HttpContext;
        if (context == null) return;

        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = true, 
            SameSite = SameSiteMode.Strict,
            Expires = DateTimeOffset.Now.AddDays(365) 
        };

        context.Response.Cookies.Append(USER_ID_COOKIE, userId, cookieOptions);
    }

    public string? GetUserIdFromCookie()
    {
        var context = _httpContextAccessor.HttpContext;
        if (context == null) return null;

        context.Request.Cookies.TryGetValue(USER_ID_COOKIE, out var userId);
        return userId;
    }

    public bool IsReturningUser(string userId, IEnumerable<string> previousParticipants)
    {
        return previousParticipants.Contains(userId);
    }

    private static string GenerateUserId()
    {
        // Tạo userId duy nhất bằng UUID
        return Guid.NewGuid().ToString();
    }
}

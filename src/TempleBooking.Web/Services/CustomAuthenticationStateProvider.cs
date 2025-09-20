using Microsoft.AspNetCore.Components.Authorization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace TempleBooking.Web.Services;

public class CustomAuthenticationStateProvider : AuthenticationStateProvider
{
    private readonly ILogger<CustomAuthenticationStateProvider> _logger;
    private ClaimsPrincipal _currentUser = new(new ClaimsIdentity());

    public CustomAuthenticationStateProvider(ILogger<CustomAuthenticationStateProvider> logger)
    {
        _logger = logger;
    }

    public override Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        return Task.FromResult(new AuthenticationState(_currentUser));
    }

    public async Task SetAuthenticationStateAsync(string token)
    {
        try
        {
            var claims = ParseClaimsFromJwt(token).ToList();
            // Add the token as a claim for later retrieval
            claims.Add(new Claim("token", token));
            
            var identity = new ClaimsIdentity(claims, "jwt");
            _currentUser = new ClaimsPrincipal(identity);
            
            NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error setting authentication state");
            await ClearAuthenticationStateAsync();
        }
    }

    public Task ClearAuthenticationStateAsync()
    {
        _currentUser = new ClaimsPrincipal(new ClaimsIdentity());
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
        return Task.CompletedTask;
    }

    private IEnumerable<Claim> ParseClaimsFromJwt(string jwt)
    {
        var handler = new JwtSecurityTokenHandler();
        var token = handler.ReadJwtToken(jwt);
        
        var claims = new List<Claim>();
        
        foreach (var claim in token.Claims)
        {
            // Map JWT claim types to standard claim types
            var claimType = claim.Type switch
            {
                "sub" => ClaimTypes.NameIdentifier,
                "email" => ClaimTypes.Email,
                "given_name" => ClaimTypes.GivenName,
                "family_name" => ClaimTypes.Surname,
                "role" => ClaimTypes.Role,
                "name" => ClaimTypes.Name,
                _ => claim.Type
            };
            
            claims.Add(new Claim(claimType, claim.Value));
        }
        
        return claims;
    }

    public bool IsAuthenticated => _currentUser.Identity?.IsAuthenticated ?? false;
    
    public string? GetUserId() => _currentUser.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    
    public string? GetUserEmail() => _currentUser.FindFirst(ClaimTypes.Email)?.Value;
    
    public string? GetUserName() => _currentUser.FindFirst(ClaimTypes.Name)?.Value;
    
    public IEnumerable<string> GetUserRoles() => _currentUser.FindAll(ClaimTypes.Role).Select(c => c.Value);
    
    public bool IsInRole(string role) => _currentUser.IsInRole(role);
    
    public string? GetToken() => _currentUser.FindFirst("token")?.Value;
}
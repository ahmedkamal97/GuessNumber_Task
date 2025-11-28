using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;

namespace BFF.API;

public interface IBffService
{
    Task<string> RegisterAsync(UserDto user);
    Task<AuthResponse?> LoginAsync(UserDto user);
    Task<string> StartGameAsync(int userId);
    Task<string> MakeGuessAsync(GuessDto guess);
}

public class BffServiceImplementation : IBffService
{
    private readonly IHttpClientFactory _http;
    private readonly IConfiguration _config;
    private readonly string _userServiceUrl;
    private readonly string _gameUrl;

    private string? _jwtToken;

    public BffServiceImplementation(IHttpClientFactory http, IConfiguration config)
    {
        _http = http;
        _config = config;
        _userServiceUrl = config["Services:UserServiceUrl"] ?? "";
        _gameUrl = config["Services:GameUrl"] ?? "";
    }

    public async Task<string> RegisterAsync(UserDto user)
    {
        var client = _http.CreateClient();
        var resp = await client.PostAsJsonAsync($"{_userServiceUrl}/api/user/register", user);
        return await resp.Content.ReadAsStringAsync();
    }

    public async Task<AuthResponse?> LoginAsync(UserDto user)
    {
        var client = _http.CreateClient();

        var resp = await client.PostAsJsonAsync($"{_userServiceUrl}/api/user/login", user);

        if (!resp.IsSuccessStatusCode)
            return null;

        var result = await resp.Content.ReadFromJsonAsync<AuthResult>();

        if (result == null || !result.IsSuccess)
            return null;

        var token = GenerateJwt(result.UserId, user.Username);

        _jwtToken = token;

        return new AuthResponse
        {
            IsSuccess = true,
            Token = token,
            UserId = result.UserId,
            Username = user.Username
        };
    }

    private string GenerateJwt(int userId, string username)
    {
        var jwtSection = _config.GetSection("Jwt");

        var keyString = jwtSection["Key"] ?? throw new InvalidOperationException("JWT Key is missing");
        var issuer = jwtSection["Issuer"];
        var audience = jwtSection["Audience"];
        var expireMinutes = int.Parse(jwtSection["ExpireMinutes"] ?? "60");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyString));

        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
    {
        new Claim("userId", userId.ToString()),
        new Claim("username", username)
    };

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expireMinutes),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }


    public async Task<string> StartGameAsync(int userId)
    {
        var client = _http.CreateClient();

        if (!string.IsNullOrEmpty(_jwtToken))
            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _jwtToken);

        var resp = await client.PostAsync($"{_gameUrl}/api/Game/start?userId={userId}", null);
        return await resp.Content.ReadAsStringAsync();
    }

    public async Task<string> MakeGuessAsync(GuessDto guess)
    {
        var client = _http.CreateClient();

        if (!string.IsNullOrEmpty(_jwtToken))
            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _jwtToken);

        var resp = await client.PostAsJsonAsync($"{_gameUrl}/api/Game/guess", guess);
        return await resp.Content.ReadAsStringAsync();
    }
}

// DTOs
public record UserDto(string Username, string Password);
public record GuessDto(int UserId, int Number);
public record AuthResult(bool IsSuccess, int UserId);



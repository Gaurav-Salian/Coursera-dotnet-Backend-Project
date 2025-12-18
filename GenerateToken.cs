// GenerateToken.cs
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

public static class TokenHelper
{
    public static void PrintValidToken()
    {
        const string SecretKey = "TechHiveSuperSecretKey123!@#2025";
        var key = Encoding.ASCII.GetBytes(SecretKey);

        var claims = new[]
        {
            new Claim("sub", "123"),
            new Claim("name", "Admin User")
        };

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddYears(100),
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256Signature)
        );

        var jwt = new JwtSecurityTokenHandler().WriteToken(token);

        Console.WriteLine("YOUR 100% VALID TOKEN (COPY THIS):");
        Console.WriteLine(jwt);
        Console.WriteLine("\nPress Enter to exit...");
        Console.ReadLine();
    }
}
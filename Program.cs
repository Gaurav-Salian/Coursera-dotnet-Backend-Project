// Program.cs – COMPLETE REPLACEMENT (copy-paste this entire file)
using UserManagementAPI.Middleware;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseGlobalExceptionHandler();
app.UseJwtAuthentication();
app.UseRequestLogging();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// GENERATE AND PRINT A VALID TOKEN RIGHT NOW
const string SecretKey = "TechHiveSuperSecretKey123!@#2025";
var key = Encoding.ASCII.GetBytes(SecretKey);
var token = new JwtSecurityToken(
    claims: new[] { new Claim("sub", "123"), new Claim("name", "Admin") },
    expires: DateTime.UtcNow.AddYears(100),
    signingCredentials: new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
);
var jwt = new JwtSecurityTokenHandler().WriteToken(token);

Console.WriteLine("==================================================");
Console.WriteLine("YOUR 100% VALID TOKEN (COPY THIS):");
Console.WriteLine(jwt);
Console.WriteLine("==================================================");

app.Run();
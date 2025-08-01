using DotNetApiSwaggerAuth.Data;
using DotNetApiSwaggerAuth.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace DotNetApiSwaggerAuth.Services
{
    public class UsuarioService
    {
        private readonly IConfiguration _config;
        private readonly AppDbContext _context;

        public UsuarioService(IConfiguration config, AppDbContext context)
        {
            _config = config;
            _context = context;
        }

        public string? Login(Usuario login)
        {
            var user = _context.Usuarios.FirstOrDefault(u => u.Username == login.Username && u.Password == login.Password);
            if (user == null) return null;

            var keyString = _config["Jwt:Key"];
            var issuer = _config["Jwt:Issuer"];
            var audience = _config["Jwt:Audience"];

            if (string.IsNullOrEmpty(keyString))
                throw new Exception("A chave JWT (Jwt:Key) está ausente ou vazia no appsettings.json");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyString));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(1),
                Issuer = issuer,
                Audience = audience,
                SigningCredentials = creds
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}

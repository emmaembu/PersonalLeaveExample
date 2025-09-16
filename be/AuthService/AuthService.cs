using PersonalLeave.Models;
using PersonalLeave.DataAccess;
using Microsoft.Extensions.Configuration;
using System.Globalization;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using AutoMapper;
using Microsoft.AspNetCore.Identity;

namespace PersonalLeaveApp.AuthService
{
    public class AuthService : IAuthService
    {
        private readonly IPersonalLeaveDataAccess _dataAccess;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;

        public AuthService(IPersonalLeaveDataAccess dataAccess, IConfiguration configuration, IMapper mapper)
        {
            _dataAccess = dataAccess;
            _configuration = configuration;
            _mapper = mapper;
        }

        public async Task<LoginResponse?> LoginAsync(LoginRequest request)
        {
            var dbUser = await _dataAccess.GetUserAsync(request.Username);

            var user = _mapper.Map<User>(dbUser);

            if (user == null) return null;

           // bool isAdmin = request.Username.ToLower() == "admin";

            var hasher = new PasswordHasher<User>();

            var result = hasher.VerifyHashedPassword(user, user.Password, request.Password);

            if (result != PasswordVerificationResult.Success) return null;

            var token = GenerateJwt(user);

            return new LoginResponse
            {
                Token = token,
                IsAdmin = user.IsAdmin,
                Username = user.Username
            };
        }

        private string GenerateJwt(User user)
        {
            var jwtSettings = _configuration.GetSection("Jwt");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]!));

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.IsAdmin ? "Admin" : "User"),
                new Claim("IsAdminTrue", user.IsAdmin ? "Admin" : "User")
            };

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(int.Parse(jwtSettings["ExpireMinutes"]!)),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}

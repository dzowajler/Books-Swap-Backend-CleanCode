using Books_Swap_Backend_CleanCode.ViewModels.UserModels;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Books_Swap.Application.UseCases.Authentication
{
    public class JwtTokenService : IJwtTokenService
    {
        private readonly IConfigurationSection? _jwtConfiguration;

        public JwtTokenService()
        {
            _jwtConfiguration = DecodeJwtConfigurationFile();
        }

        private IConfigurationSection? DecodeJwtConfigurationFile()
        {
            var configurationFile = new ConfigurationBuilder().AddJsonFile("C:\\Users\\dzowa\\Desktop\\" +
                "Books-Swap-Backend-CleanCode\\Books-Swap-Backend-CleanCode\\Middleware\\appsettings.json").Build();
            return configurationFile.GetSection("Jwt");
        }

        public async Task<TokenResponse> GenerateAccessTokenAsync(UserViewModel userViewModel, CancellationToken cancellationToken)
        {
            var jwtToken = await Task.Run(() =>
            {
                var claims = new[]
                {
                    new Claim(JwtRegisteredClaimNames.Sub, userViewModel.UserId.ToString()),
                    new Claim(JwtRegisteredClaimNames.Name, userViewModel.UserName),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                    new Claim(ClaimTypes.NameIdentifier, userViewModel.UserId.ToString())
                };

                var key = Encoding.UTF8.GetBytes(_jwtConfiguration?["Key"]!);

                var credentails = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256);

                var jwtToken = new JwtSecurityToken(
                    issuer: _jwtConfiguration?["Issuer"],
                    audience: _jwtConfiguration?["Audience"],
                    claims: claims,
                    expires: DateTime.UtcNow.AddMinutes(double.Parse(_jwtConfiguration?["AccessTokenExpirationMinutes"]!)),
                    signingCredentials: credentails);

                return new JwtSecurityTokenHandler().WriteToken(jwtToken);
            });

            return new TokenResponse() { AccessToken = jwtToken };
        }
    }
}

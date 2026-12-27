	using Lug_crown.Business.Abstractions;
	using Lug_crown.Models;
	using Microsoft.Extensions.Configuration;
	using Microsoft.IdentityModel.Tokens;
	using System.IdentityModel.Tokens.Jwt;
	using System.Security.Claims;
	using System.Security.Cryptography;
	using System.Text;

	namespace Lug_crown.Services;

	public sealed class JwtTokenService(IConfiguration config) : IJwtTokenService
	{
		public (string Token, DateTime ExpiresAtUtc) CreateAccessToken(ApplicationUser user)
		{
			var jwt = config.GetSection("Authentication:Jwt");
			var keyValue = jwt["Key"]
				?? throw new InvalidOperationException("Authentication:Jwt:Key is not configured.");
			if (Encoding.UTF8.GetByteCount(keyValue) < 32)
				throw new InvalidOperationException("Authentication:Jwt:Key must be at least 32 bytes long.");

			var issuer = jwt["Issuer"]
				?? throw new InvalidOperationException("Authentication:Jwt:Issuer is not configured.");
			var audience = jwt["Audience"]
				?? throw new InvalidOperationException("Authentication:Jwt:Audience is not configured.");
			var accessTokenMinutes = jwt.GetValue<int?>("AccessTokenMinutes") ?? 15;
			if (accessTokenMinutes <= 0)
				throw new InvalidOperationException("Authentication:Jwt:AccessTokenMinutes must be positive.");

			var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyValue));
			var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
			var expires = DateTime.UtcNow.AddMinutes(accessTokenMinutes);

			Claim[] claims =
			[
				new("sub", user.Id.ToString()),
				new("email", user.Email),
				new("role", user.Role),
				new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
			];

			var descriptor = new SecurityTokenDescriptor
			{
				Subject = new ClaimsIdentity(claims),
				Expires = expires,
				Issuer = issuer,
				Audience = audience,
				SigningCredentials = credentials
			};

			var handler = new JwtSecurityTokenHandler();
			var securityToken = handler.CreateToken(descriptor);
			return (handler.WriteToken(securityToken), expires);
		}

		public RefreshToken CreateRefreshToken(Guid userId, out string rawToken)
		{
			rawToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
			var days = config.GetValue<int?>("Authentication:Jwt:RefreshTokenDays") ?? 7;
			if (days <= 0)
				throw new InvalidOperationException("Authentication:Jwt:RefreshTokenDays must be positive.");

			return new RefreshToken
			{
				UserId = userId,
				TokenHash = HashToken(rawToken),
				ExpiresAtUtc = DateTime.UtcNow.AddDays(days)
			};
		}

		public string HashToken(string rawToken)
		{
			var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(rawToken));
			return Convert.ToHexString(bytes);
		}
	}


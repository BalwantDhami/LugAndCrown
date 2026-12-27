namespace Lug_crown.Models
{
	public sealed class ApplicationUser
	{
		public Guid Id { get; set; } = Guid.NewGuid();
		public string Email { get; set; } = string.Empty;
		public string FullName { get; set; } = string.Empty;
		public string Role { get; set; } = "Customer";
		public string? GoogleSubject { get; set; }
		public string? PhoneNumber { get; set; }
		public List<RefreshToken> RefreshTokens { get; set; } = [];
	}

	public sealed class RefreshToken
	{
		public Guid Id { get; set; } = Guid.NewGuid();
		public Guid UserId { get; set; }
		public string TokenHash { get; set; } = string.Empty;
		public DateTime ExpiresAtUtc { get; set; }
		public DateTime? RevokedAtUtc { get; set; }
		public bool IsActive => RevokedAtUtc is null && DateTime.UtcNow < ExpiresAtUtc;
	}
}


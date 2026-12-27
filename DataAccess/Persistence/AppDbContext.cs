using Lug_crown.Models;
using Microsoft.EntityFrameworkCore;

namespace Lug_crown.DataAccess.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
	public DbSet<ApplicationUser> Users => Set<ApplicationUser>();

	public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<ApplicationUser>(entity =>
		{
			entity.HasKey(user => user.Id);
			entity.Property(user => user.Email)
				.IsRequired()
				.UseCollation("SQL_Latin1_General_CP1_CI_AS");
			entity.Property(user => user.FullName).IsRequired();
			entity.Property(user => user.Role).IsRequired();
			entity.HasIndex(user => user.Email).IsUnique();
			entity.HasIndex(user => user.GoogleSubject)
				.IsUnique()
				.HasFilter("GoogleSubject IS NOT NULL");
			entity.HasMany(user => user.RefreshTokens)
				.WithOne()
				.HasForeignKey(token => token.UserId)
				.OnDelete(DeleteBehavior.Cascade);
		});

		modelBuilder.Entity<RefreshToken>(entity =>
		{
			entity.HasKey(token => token.Id);
			entity.Property(token => token.TokenHash).IsRequired();
			entity.HasIndex(token => token.TokenHash).IsUnique();
		});
	}
}

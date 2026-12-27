using Lug_crown.Business.Abstractions;
using Lug_crown.Models;
using Microsoft.EntityFrameworkCore;

namespace Lug_crown.DataAccess.Persistence;

public sealed class UserRepository(AppDbContext db) : IUserRepository
{
	public Task<ApplicationUser?> FindByGoogleSubjectAsync(string googleSubject, CancellationToken cancellationToken) =>
		db.Users
			.Include(user => user.RefreshTokens)
			.FirstOrDefaultAsync(user => user.GoogleSubject == googleSubject, cancellationToken);

	public Task<ApplicationUser?> FindByEmailAsync(string email, CancellationToken cancellationToken) =>
		db.Users
			.Include(user => user.RefreshTokens)
			.FirstOrDefaultAsync(user => user.Email == email, cancellationToken);

	public Task<ApplicationUser?> FindByRefreshTokenHashAsync(string tokenHash, CancellationToken cancellationToken) =>
		db.Users
			.Include(user => user.RefreshTokens)
			.FirstOrDefaultAsync(user => user.RefreshTokens.Any(token => token.TokenHash == tokenHash), cancellationToken);

	public void Add(ApplicationUser user) => db.Users.Add(user);

	public Task SaveChangesAsync(CancellationToken cancellationToken) => db.SaveChangesAsync(cancellationToken);
}

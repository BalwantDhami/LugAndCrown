using Lug_crown.Models;

namespace Lug_crown.Business.Abstractions;

public interface IUserRepository
{
	Task<ApplicationUser?> FindByGoogleSubjectAsync(string googleSubject, CancellationToken cancellationToken);

	Task<ApplicationUser?> FindByEmailAsync(string email, CancellationToken cancellationToken);

	Task<ApplicationUser?> FindByRefreshTokenHashAsync(string tokenHash, CancellationToken cancellationToken);

	void Add(ApplicationUser user);

	Task SaveChangesAsync(CancellationToken cancellationToken);
}

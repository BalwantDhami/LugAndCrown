using Google.Apis.Auth;
using Lug_crown.Business.Abstractions;

namespace Lug_crown.DataAccess.Authentication;

public sealed class GoogleIdentityValidator : IGoogleIdentityValidator
{
	public async Task<GoogleIdentity?> ValidateAsync(string idToken, string audience)
	{
		try
		{
			var payload = await GoogleJsonWebSignature.ValidateAsync(
				idToken,
				new GoogleJsonWebSignature.ValidationSettings { Audience = [audience] });

			return new GoogleIdentity(payload.Subject, payload.Email, payload.Name, payload.EmailVerified);
		}
		catch (InvalidJwtException)
		{
			return null;
		}
	}
}

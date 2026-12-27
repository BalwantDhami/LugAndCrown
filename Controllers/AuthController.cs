using Lug_crown.Business.Abstractions;
using Lug_crown.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lug_crown.Controllers
{
	[ApiController]
	[Route("api/auth")]
	public class AuthController : ControllerBase
	{
		private readonly IAuthService authService;

		public AuthController(IAuthService authService)
		{
			this.authService = authService;
		}

		[HttpPost("google")]
		public async Task<ActionResult<AuthResponse>> LoginWithGoogle(
			[FromBody] GoogleLoginRequest request,
			CancellationToken ct)
		{
			if (string.IsNullOrWhiteSpace(request.IdToken))
				return BadRequest("Google ID token is required.");

			var result = await authService.LoginWithGoogleAsync(request.IdToken, ct);
			return ToActionResult(result);
		}

		[HttpPost("refresh")]
		public async Task<ActionResult<AuthResponse>> Refresh(
			[FromBody] RefreshTokenRequest request,
			CancellationToken ct)
		{
			if (string.IsNullOrWhiteSpace(request.RefreshToken))
				return BadRequest("Refresh token is required.");

			var result = await authService.RefreshAsync(request.RefreshToken, ct);
			return ToActionResult(result);
		}

		private ActionResult<AuthResponse> ToActionResult(AuthResult result)
		{
			if (result.Response is not null)
				return Ok(result.Response);

			return result.Failure switch
			{
				AuthFailure.GoogleSignInNotConfigured => Problem(
					"Google sign-in is not configured.",
					statusCode: StatusCodes.Status500InternalServerError),
				AuthFailure.InvalidGoogleToken => Unauthorized("Invalid Google ID token."),
				AuthFailure.GoogleEmailNotVerified => Unauthorized("Google email is not verified."),
				AuthFailure.EmailLinkedToAnotherGoogleAccount => Unauthorized(
					"This email is linked to a different Google account."),
				AuthFailure.InvalidOrExpiredRefreshToken => Unauthorized("Invalid or expired refresh token."),
				_ => throw new InvalidOperationException("Authentication result did not contain a response or failure.")
			};
		}

		[Authorize]
		[HttpGet("me")]
		public IActionResult Me() => Ok(new
		{
			UserId = User.FindFirst("sub")?.Value,
			Email = User.FindFirst("email")?.Value,
			Role = User.FindFirst("role")?.Value
		});
	}
}

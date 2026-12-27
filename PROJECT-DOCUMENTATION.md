# Lug and Crown - Project Documentation

**Project:** Lug and Crown  
**Description:** An e-commerce platform for buying, discovering, and rediscovering exceptional quartz, automatic, manual-winding, vintage, and antique watches, with a focus on restoration and resale.  
**Last Updated:** 2026-12-22

## Documentation Format

All development updates will be recorded in chronological date-wise sections using this structure:

```markdown
## YYYY-MM-DD

### Added
- Functionality or feature implemented

### Changed
- Existing behavior or code changed

### Fixed
- Bug or issue resolved

### Technical Notes
- Architecture, configuration, dependencies, or implementation details

### Verification
- Build, test, or manual verification performed
```

## 2026-12-22

### Added
- Added a date-wise project documentation file for recording functionality and development changes.
- Split the backend into three projects: API/presentation (`Lug&crown.csproj`), business (`Business/LugAndCrown.Business.csproj`), and data access (`DataAccess/LugAndCrown.DataAccess.csproj`).
- Added authentication service, repository, and Google identity validation abstractions to separate responsibilities between tiers.
- Added Swagger/OpenAPI support in the ASP.NET Core application.
- Added controllers and the controller routing setup.
- Added the initial Angular UI project.
- Added EF Core SQLite persistence for application users and refresh tokens.
- Added JWT bearer authentication and Google sign-in/refresh-token endpoints.

### Changed
- Configured the ASP.NET Core application entry point in `Program.cs`.
- Configured Swagger UI for development environments.
- Registered business and data-access services through tier-specific dependency-injection extensions; the API composes the tiers and configures JWT authentication.
- Moved auth DTOs, user entities, and token creation into the business project; moved EF Core persistence and Google token validation into the data-access project.
- Created the SQLite schema on application startup for the initial development setup.
- Kept authentication request/response records directly in the `Lug_crown.Contracts` namespace, imported by controllers with a normal namespace using directive.
- Removed the unused WeatherForecast sample endpoint/model and empty folders left by the three-tier migration.

### Fixed
- Removed the duplicate/nested `AuthController` declaration and used `ControllerBase` for API endpoints.
- Corrected missing database/query types and aligned Google/JWT settings with the `Authentication` configuration section.
- Added explicit configuration checks for the JWT signing key and token lifetimes.
- Prevented linking a verified Google email to a different existing Google subject.

### Technical Notes
- Backend: ASP.NET Core targeting .NET 10.
- API documentation: OpenAPI and Swashbuckle Swagger.
- Database: SQLite via EF Core; schema currently initializes with `EnsureCreatedAsync` and should move to migrations before production schema changes.
- JWT signing key must be at least 32 bytes and kept outside tracked configuration. Configure local credentials from the backend project directory with `dotnet user-secrets set "Authentication:Jwt:Key" "<at-least-32-byte-random-secret>"` and `dotnet user-secrets set "Authentication:Google:ClientId" "<Google-OAuth-client-id>"`.
- Google client ID must be configured before using Google sign-in. The API fails at startup with a clear error if the JWT signing key is missing.
- Frontend: Angular application located in `LugAndCrownUI`.
- Main backend entry point: `Program.cs`.
- Backend project file: `Lug&crown.csproj`.

### Verification
- Full solution build succeeded after the three-tier restructuring and cleanup.
- Post-restructure runtime smoke test confirmed SQLite schema creation, a `401 Unauthorized` response from `GET /api/auth/me` without a bearer token, and a `400 Bad Request` for an empty Google ID token.

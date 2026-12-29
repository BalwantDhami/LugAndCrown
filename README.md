# LugAndCrown

For date-wise development records and project updates, see [Project Documentation](PROJECT-DOCUMENTATION.md).

## Backend Structure

- **Presentation/API:** ASP.NET Core project at the repository root (`Lug&crown.csproj`), containing controllers and application startup.
- **Business:** `Business/LugAndCrown.Business.csproj`, containing authentication use cases, contracts, domain models, and service interfaces.
- **Data access:** `DataAccess/LugAndCrown.DataAccess.csproj`, containing EF Core persistence, repository implementations, and Google identity validation.
- Dependencies flow from the API to the business and data-access tiers, and from data access to business abstractions. The business tier does not depend on the data-access tier.

## Logging and monitoring

The API writes structured `ILogger` messages to the console during local development. ASP.NET Core and Entity Framework Core diagnostics use the same logging pipeline. Azure Application Insights collects request, dependency, exception, and application log telemetry when configured.

For Azure, set the App Service application setting `APPLICATIONINSIGHTS_CONNECTION_STRING` to the connection string from your Application Insights resource. For local testing, set the same environment variable or configure `ApplicationInsights:ConnectionString` using .NET user secrets. No connection string is committed to this repository. Application logs are emitted at Information and above; Microsoft framework logs are limited to Warning and above.

Lug & Crown is more than an online watch store. It's a celebration of timeless craftsmanship, elegance, and the stories behind every timepiece. Your vision of bringing antique watches back to life gives the brand a distinctive identity.

Here are three beautifully crafted descriptions, each with a different style.

✨ Option 1: Elegant & Luxury (Recommended)
Lug & Crown

Where Time Meets Timeless Elegance.

At Lug & Crown, we believe every watch tells a story, and some stories deserve to be told again.

Discover a world of exceptional timepieces, from classic quartz watches and sophisticated automatic movements to beautifully crafted manual-winding watches and rare vintage treasures.

Our passion goes beyond selling watches. We breathe new life into forgotten timepieces, carefully restoring antique and vintage watches to preserve their heritage, craftsmanship, and timeless charm.

Whether you're searching for your next everyday companion, a remarkable collector's piece, or a lovingly restored vintage watch, Lug & Crown is your destination for buying, discovering, and rediscovering extraordinary timepieces.

Because true elegance never goes out of time.

⌚ Option 2: Modern & Premium E-Commerce
Lug & Crown

Timeless Watches. Remarkable Stories.

Welcome to Lug & Crown, your destination for watches that combine style, history, and craftsmanship.

Explore our collection of quartz, automatic, manual-winding, vintage, and antique watches, thoughtfully brought together for enthusiasts, collectors, and everyday watch lovers.

At the heart of Lug & Crown lies a passion for restoration and rediscovery. We give pre-owned and forgotten watches a second life, transforming yesterday's treasured timepieces into tomorrow's cherished possessions.

From modern classics to vintage masterpieces, we make it possible to own a piece of history.

Lug & Crown | Every Second Deserves a Story.

🕰️ Option 3: Heritage & Storytelling
Lug & Crown

Reviving Time. Preserving Stories.

A watch is never just an instrument that tells time. It is a reflection of craftsmanship, a keeper of memories, and a timeless expression of individuality.

At Lug & Crown, we celebrate the art of watchmaking through a carefully selected collection of quartz, manual-winding, automatic, and antique timepieces.

We believe that great watches deserve more than one lifetime. Through thoughtful restoration and resale, we revive vintage treasures, preserve their original character, and give them the opportunity to create new memories with new owners.

From the precision of modern movements to the nostalgic beauty of antique watches, every piece at Lug & Crown carries its own unique story.

We don't just sell watches. We give time a second life.

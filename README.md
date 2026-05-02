# Card API

Small ASP.NET Core Web API for cards, purchase transactions, and Treasury-based currency conversion.

## Stack

- .NET 8
- ASP.NET Core Web API
- EF Core with SQLite
- xUnit integration and unit tests

## Structure

The application follows a repository-service-controller flow:

- Controllers in `src/CardApi/Controllers`
- Services in `src/CardApi.Application/Services`
- Service interfaces in `src/CardApi.Application/Services/Interfaces`
- Repository interfaces in `src/CardApi.Application/Repositories`
- Repository implementations in `src/CardApi.Infrastructure/Repositories`
- EF Core data access in `src/CardApi.Infrastructure/Persistence`

## Architecture Notes

- Monetary values use a domain `Money` value object instead of passing raw `decimal` and currency code pairs through the core model.
- Currency conversion rules live behind `ICurrencyConversionService`, which keeps card and transaction services focused on use cases.
- Treasury rate lookups are cached in memory to avoid repeated external API calls for the same currency data.
- Database initialization uses EF Core migrations rather than `EnsureCreated`, which is closer to a production deployment flow.

## What It Does

- Create a card with a credit limit and base currency
- Store purchase transactions against a card
- Retrieve a stored transaction converted to another supported currency using the latest Treasury rate on or before the purchase date within the prior 6 months
- Retrieve a card's available balance converted to another supported currency using the latest Treasury rate

## Run

```powershell
dotnet restore --configfile NuGet.Config
dotnet run --project .\src\CardApi\CardApi.csproj
```

The API defaults to SQLite with a local `cardapi.db` file.

Swagger is available in development at the local app URL.

## Run With Docker

Build the image:

```powershell
docker build -t card-api .
```

Run the container:

```powershell
docker run --rm -p 8080:8080 -v "${PWD}/data:/app/data" -e ConnectionStrings__CardApi="Data Source=/app/data/cardapi.db" card-api
```

Then open:

- `http://localhost:8080/swagger`

The mounted `data` folder keeps the SQLite database outside the container so data survives restarts.

## Test

```powershell
dotnet test --configfile NuGet.Config
```

## Example Requests

Create a card:

```http
POST /api/cards
Content-Type: application/json

{
  "creditLimit": 1000,
  "currencyCode": "USD"
}
```

Create a transaction:

```http
POST /api/cards/{cardId}/transactions
Content-Type: application/json

{
  "description": "Flight",
  "transactionDate": "2025-04-01",
  "amount": 120
}
```

Retrieve a converted transaction:

```http
GET /api/transactions/{transactionId}?currency=JPY
```

Retrieve available balance:

```http
GET /api/cards/{cardId}/available-balance?currency=AUD
```

## Notes

- Transaction amounts are stored in the card's base currency.
- The Treasury dataset uses descriptive currency names rather than ISO codes, so the app maps a practical set of supported ISO currency codes to Treasury dataset values.
- Integration tests stub Treasury responses so the test suite is deterministic and does not require internet access.

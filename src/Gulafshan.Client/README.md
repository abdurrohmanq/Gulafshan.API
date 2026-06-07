# Gulafshan.Client

HTTP client library for communicating with the [Gulafshan API](https://github.com/abdurrohmanq).  
Provides typed methods to retrieve customer and seller identity data by user ID.

## Installation

```bash
dotnet add package Gulafshan.Client
```

## Getting Started

### 1. Register the client

In your `Program.cs` or `Startup.cs`:

```csharp
builder.Services.AddGulafshanClient(options =>
{
    options.Url = "https://your-gulafshan-api-url";
});
```

Or configure via `appsettings.json`:

```json
{
  "GulafshanClient": {
    "Url": "https://your-gulafshan-api-url"
  }
}
```

```csharp
builder.Services.AddGulafshanClient();
```

### 2. Inject and use

```csharp
public class MyService(IGulafshanClient client)
{
    public async Task DoWork(Guid userId)
    {
        // Get customer ID by user ID
        var customerId = await client.GetCustomerId(userId);

        // Get seller ID and store ID by user ID
        var (sellerId, storeId) = await client.GetSellerIds(userId);
    }
}
```

## API

| Method | Returns | Description |
|---|---|---|
| `GetCustomerId(Guid userId)` | `Guid` | Returns the customer ID linked to the given user |
| `GetSellerIds(Guid userId)` | `(Guid SellerId, Guid StoreId)` | Returns the seller ID and store ID linked to the given user |

## Authentication

The client automatically attaches the current request's bearer token via `AuthenticationDelegatingHandler`.  
No manual token handling is required.

## License

[MIT](LICENSE)

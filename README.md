[![](https://img.shields.io/nuget/v/soenneker.equibles.openapiclientutil.svg?style=for-the-badge)](https://www.nuget.org/packages/soenneker.equibles.openapiclientutil/)
[![](https://img.shields.io/github/actions/workflow/status/soenneker/soenneker.equibles.openapiclientutil/publish-package.yml?style=for-the-badge)](https://github.com/soenneker/soenneker.equibles.openapiclientutil/actions/workflows/publish-package.yml)
[![](https://img.shields.io/nuget/dt/soenneker.equibles.openapiclientutil.svg?style=for-the-badge)](https://www.nuget.org/packages/soenneker.equibles.openapiclientutil/)

# ![](https://user-images.githubusercontent.com/4441470/224455560-91ed3ee7-f510-4041-a8d2-3fc093025112.png) Soenneker.Equibles.OpenApiClientUtil
### A dependency injection utility for the typed Equibles client.

## Installation

```
dotnet add package Soenneker.Equibles.OpenApiClientUtil
```

## Usage

Set `Equibles__ApiKey` in the environment or provide `Equibles:ApiKey` through configuration. Register the client in the application host.

```csharp
using Soenneker.Equibles.OpenApiClientUtil.Registrars;

services.AddEquiblesOpenApiClientUtilAsSingleton();
```

Inject `IEquiblesOpenApiClientUtil` and reuse the client across requests.

```csharp
var client = await clientUtil.Get(cancellationToken);
var prices = await client.V1.Stocks["AAPL"].Prices.GetAsync(cancellationToken: cancellationToken);
```

Only override `Equibles:ClientBaseUrl` with a trusted endpoint. The shared HTTP client sends your API key to that address.

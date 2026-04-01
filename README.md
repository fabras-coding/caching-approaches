# Caching Approaches (ASP.NET Core Minimal API)

This project demonstrates three common caching strategies in an ASP.NET Core Minimal API:

1. **In-Memory Cache** using `IMemoryCache`
2. **Distributed Cache** using Redis via `IDistributedCache`
3. **Hybrid Cache Pattern** combining memory + distributed cache

The API is intentionally simple and uses hardcoded sample data to focus on cache behavior.

## What Is Implemented

### 1) In-Memory Cache (`/products`)
- Stores a list of products in process memory.
- Cache key: `products`
- Expiration: **5 minutes**
- Best for fast, single-instance lookups.

Flow:
- If `products` exists in memory cache, return it.
- Otherwise, simulate a DB call, cache the result, and return it.

### 2) Distributed Cache with Redis (`/users`)
- Stores serialized user data in Redis.
- Cache key: `users`
- Expiration: **5 minutes**
- Best for multi-instance apps where cache should be shared.

Flow:
- Try to read `users` from Redis.
- If found, return `From cache: ...`
- Otherwise, simulate DB/API data, write to Redis, and return `From DB/API Call: ...`

### 3) Hybrid Cache Pattern (`/hybrid`)
- Uses both memory cache and Redis for layered performance.
- Cache key: `data`
- Memory TTL: **1 minute**
- Redis TTL: **5 minutes**

Flow:
- First check memory cache (fastest path).
- If miss, check Redis and promote value into memory cache.
- If miss again, simulate DB/API call and write to both Redis and memory cache.

This is useful when you want very low-latency local hits while still sharing cache across instances.

## Tech Stack

- ASP.NET Core Minimal API (`net10.0`)
- `Microsoft.Extensions.Caching.StackExchangeRedis`
- `Microsoft.AspNetCore.OpenApi`
- Redis (Docker)

## Prerequisites

- .NET SDK 10.0+
- Docker Desktop (or any Docker Engine)

## Run the Project

### 1) Start Redis

From the project root:

```bash
docker compose up -d
```

This uses `docker-compose.yml` to start Redis on `localhost:6379`.

To verify Redis is running:

```bash
docker ps
```

### 2) Restore and run the API

```bash
dotnet restore
dotnet run
```

By default (Development profile), the app listens on:
- `http://localhost:5071`
- `https://localhost:7133`

## Test Endpoints

Use browser, Postman, curl, or the included `.http` file (after updating it to match the existing endpoints).

### Products (In-Memory)

```bash
curl http://localhost:5071/products
```

### Users (Redis Distributed Cache)

```bash
curl http://localhost:5071/users
```

Call it twice quickly:
- First call should indicate DB/API source.
- Second call should indicate cached response.

### Hybrid (Memory + Redis)

```bash
curl http://localhost:5071/hybrid
```

Call it repeatedly to observe:
- Immediate memory hits
- Fallback to Redis after memory TTL expires
- Fresh load after both TTLs expire

## Useful Commands

Stop Redis:

```bash
docker compose down
```

Stop Redis and remove persisted data/volumes:

```bash
docker compose down -v
```

Build project:

```bash
dotnet build
```

## Notes

- Redis connection is currently hardcoded to `localhost:6379` in `Program.cs`.
- Data is mocked to demonstrate cache behavior; no database is required.
- OpenAPI is enabled in Development.

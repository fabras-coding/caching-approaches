using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddMemoryCache();
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = "localhost:6379";
});

var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/products", async (IMemoryCache cache) =>
{
    
    if(!cache.TryGetValue("products", out List<string> products))
    {
        
        //It could be a DB call to get the products
        products = new List<string>(){"LG Ultrawide Monitor", "Mouse RBG", "Gamer Keyboard"};

        cache.Set("products", products, TimeSpan.FromMinutes(5));        
    }

    return products;

});

app.MapGet("/users", async (IDistributedCache cache) =>
{
   var cached = await cache.GetStringAsync("users");

   if(cached is not null)
    return Results.Ok($"From cache: {cached}");

    //It could be a DB call or an API Request
    var users = "[\"John\", \"Monica\" , \"Mike\"]";

    await cache.SetStringAsync("users", users, new DistributedCacheEntryOptions
    {
        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
    });

    return Results.Ok($"From DB/API Call: {users}");

});

app.MapGet("/hybrid", async(IMemoryCache memoryCache, IDistributedCache distributedCache) =>
{

    if(memoryCache.TryGetValue("data", out string value))
        return $"Got from memory cache: {value}";

    value = await distributedCache.GetStringAsync("data");

    if(value is not null)
    {
        memoryCache.Set("data",value, TimeSpan.FromMinutes(1));
        return $"Got from distributed cache and setting to memCache: {value}";
    }

    
    //it could be a DB call or an API request
    value = "Hybrid cached value";

    await distributedCache.SetStringAsync("data", value, new DistributedCacheEntryOptions{ AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)});
    memoryCache.Set("data", value, TimeSpan.FromMinutes(1));

    return $"From DB/API request: {value}";

    


});


app.Run();


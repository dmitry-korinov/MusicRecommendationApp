using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;

var builder = WebApplication.CreateBuilder(args);

//  Add Distributed Memory Cache and Session Services
builder.Services.AddDistributedMemoryCache(); // Stores sessions in web server memory
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Session expires after 30 minutes of inactivity
    options.Cookie.HttpOnly = true;                // Security: JavaScript cannot read this cookie
    options.Cookie.IsEssential = true;             // Essential for anonymous chat tracking
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // HTTPS only
});

builder.Services.AddControllersWithViews();

builder.Services.AddSingleton<IValidateOptions<FoundryAgentOptions>, FoundryAgentOptionsValidator>();
builder.Services.AddOptions<FoundryAgentOptions>()
    .Bind(builder.Configuration.GetSection(FoundryAgentOptions.SectionName))
    .ValidateOnStart();

// Dependency injection
builder.Services.AddScoped<IAISearchService, AISearchService>();
builder.Services.AddScoped<IScopedEmbeddingCache, ScopedEmbeddingCache>();
builder.Services.AddScoped<IMusicAgent, MusicAgent>();
builder.Services.AddDbContext<MusicDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("MusicDatabase"),
        sqlServerOptions => sqlServerOptions.EnableRetryOnFailure()));
builder.Services.AddScoped<IMusicDatabase, AzureSqlMusicDatabase>();
foreach (var methodName in new[]
{
    nameof(AISearchService.SearchByFullDescriptionAsync),
    nameof(AISearchService.SearchByReviewsAsync),
    nameof(AISearchService.SearchByTagsAsync)
})
{
    var capturedMethodName = methodName;
    builder.Services.AddSingleton<AITool>(sp =>
    {
        var methodInfo = typeof(AISearchService).GetMethod(capturedMethodName)!;

        return AIFunctionFactory.Create(
            methodInfo,
            createInstanceFunc: (arguments) =>
            {
                // Crucial: When the AI calls this tool, fetch the current request's scoped service!
                var scopeProvider = arguments.Services
                    ?? throw new InvalidOperationException("No execution scope found.");

                return scopeProvider.GetRequiredService<IAISearchService>();
            }
        );
    });
}


// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("DevCors", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

await using (AsyncServiceScope seedScope = app.Services.CreateAsyncScope())
{
    IMusicDatabase musicDatabase = seedScope.ServiceProvider.GetRequiredService<IMusicDatabase>();
    await musicDatabase.EnsureSeededAsync();
}

if (app.Environment.IsDevelopment())
{
    app.UseCors("DevCors");
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    // In production, allow requests from the same domain (SPA is served from same origin)
    app.UseCors("DevCors");
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseSession();

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// API route for your chatbot endpoints
app.MapControllerRoute(
    name: "api",
    pattern: "api/{controller}/{action=Index}/{id?}");

// Serve the React SPA - fallback to index.html for all non-API routes
app.MapFallbackToFile("index.html");

app.Run();
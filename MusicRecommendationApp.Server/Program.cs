var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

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

// ✅ CORS must come BEFORE routing/auth
if (app.Environment.IsDevelopment())
{
    app.UseCors("DevCors");

    // ✅ Swagger only in development
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// ✅ Removed app.UseHttpsRedirection() — you're running http only right now
// Add it back only when you have a valid HTTPS cert configured

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// ✅ FIXED: restore the standard MVC route so "/" works
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// ✅ API route for your chatbot endpoints
app.MapControllerRoute(
    name: "api",
    pattern: "api/{controller}/{action=Index}/{id?}");

// ✅ REMOVED MapFallbackToFile — no wwwroot/index.html exists yet
// Add this back ONLY after you build and copy your React app into wwwroot

app.Run();
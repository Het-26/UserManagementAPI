using UserManagementAPI.Middleware;
using UserManagementAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// ── Services ──────────────────────────────────────────────────────────────────
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title       = "User Management API",
        Version     = "v1",
        Description = "A RESTful API for managing users — built with ASP.NET Core 8 and Microsoft Copilot."
    });
    // Include XML comments if available
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
        c.IncludeXmlComments(xmlPath);
});

// Register in-memory user service as Singleton (data lives for app lifetime)
builder.Services.AddSingleton<IUserService, UserService>();

var app = builder.Build();

// ── Middleware pipeline (order matters) ───────────────────────────────────────
// 1. Global exception handler — outermost so it catches everything
app.UseGlobalExceptionHandling();

// 2. Request/response logger
app.UseRequestLogging();

// 3. Swagger UI (available in all environments for demo purposes)
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "User Management API v1");
    c.RoutePrefix = string.Empty; // Swagger at root: https://localhost:{port}/
});

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

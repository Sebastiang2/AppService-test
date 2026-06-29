var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/", () => new
{
    message = "Cetchapp Test API is running",
    environment = app.Environment.EnvironmentName,
    time = DateTime.UtcNow
});

app.MapGet("/health", () => Results.Ok(new
{
    status = "Healthy",
    service = "Cetchapp.TestApi",
    time = DateTime.UtcNow
}));

app.MapGet("/api/version", () => new
{
    app = "Cetchapp Test API",
    version = "1.0.0"
});

app.MapGet("/api/config", () => new
{
    environment = app.Environment.EnvironmentName,
    testSetting = Environment.GetEnvironmentVariable("CETCHAPP_TEST_SETTING") ?? "Not configured"
});

app.MapGet("/api/mobile-test", () => new
{
    message = "Hello from Azure-ready C# backend",
    mobileApp = "Cetchapp",
    success = true
});

app.MapPost("/api/login-test", () => Results.Ok(new
{
    message = "Dummy login successful",
    token = "test-token-only",
    user = new
    {
        id = 1,
        name = "Test User"
    }
}));

app.Run();
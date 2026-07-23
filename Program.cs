using SpamDetectionAPI.Database;
using SpamDetectionAPI.Middleware;
using SpamDetectionAPI.Services;
using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);

//
// ✅ CORS (ONLY ONCE)
//
builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactPolicy", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});
//
// ✅ MongoDB Settings
//
builder.Services.Configure<MongoDbSettings>(
    builder.Configuration.GetSection("MongoDbSettings"));

//
// ✅ Mongo Client
//
builder.Services.AddSingleton<IMongoClient>(sp =>
{
    var settings = builder.Configuration
        .GetSection("MongoDbSettings")
        .Get<MongoDbSettings>();

    if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
        throw new Exception("MongoDbSettings.ConnectionString missing");

    return new MongoClient(settings.ConnectionString);
});

builder.Services.AddSingleton<IMongoDatabase>(sp =>
{
    var client = sp.GetRequiredService<IMongoClient>();

    var settings = builder.Configuration
        .GetSection("MongoDbSettings")
        .Get<MongoDbSettings>();

    if (settings == null || string.IsNullOrWhiteSpace(settings.DatabaseName))
        throw new Exception("MongoDbSettings.DatabaseName missing");

    return client.GetDatabase(settings.DatabaseName);
});

//
// ✅ SERVICES
//
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<RegistrationService>();
builder.Services.AddScoped<ValidationService>();
builder.Services.AddScoped<SpamScoringService>();
builder.Services.AddScoped<LoggingService>();
builder.Services.AddHttpClient<VpnDetectionService>();

var app = builder.Build();

//
// ✅ MIDDLEWARE ORDER (VERY IMPORTANT)
//
app.UseCors("ReactPolicy");

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthorization();

app.UseMiddleware<ErrorLoggingMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();

app.MapControllers();

app.MapGet("/", () =>
{
    return Results.Ok(new
    {
        Project = "AI Spam Registration System API",
        Status = "Running",
        Swagger = "/swagger",
        Author = "Sharifa Ashraf"
    });
});

app.Run();
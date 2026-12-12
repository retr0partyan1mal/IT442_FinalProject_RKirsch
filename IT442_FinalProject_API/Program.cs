using Microsoft.EntityFrameworkCore;
using IT442_FinalProject_ClassLibrary.Models;

var builder = WebApplication.CreateBuilder(args);

// Register controllers
builder.Services.AddControllers();

// Register Entity Framework database context
builder.Services.AddDbContext<MMABooksContext>(options =>
{
    string connectionString =
        Environment.GetEnvironmentVariable("MMABOOKS_CONNECTION")
        ?? throw new InvalidOperationException(
            "MMABOOKS_CONNECTION environment variable is missing.");

    options.UseMySql(
        connectionString,
        ServerVersion.AutoDetect(connectionString));
});

var app = builder.Build();

app.MapControllers();

app.Run();

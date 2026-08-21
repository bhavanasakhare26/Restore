using API.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddDbContext<StoreContext>(opt =>
{
    opt.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// Add health checks
builder.Services.AddHealthChecks()
    .AddDbContextCheck<StoreContext>();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapControllers();

// Map health check endpoint
app.MapHealthChecks("/health");

DbInitializer.InitDb(app);

app.Run();

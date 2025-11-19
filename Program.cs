using Microsoft.EntityFrameworkCore;
using MyKestrelApp.Data;
using MyKestrelApp.Services;

var builder = WebApplication.CreateBuilder(args);

// Enable Kestrel
builder.WebHost.UseKestrel(options =>
{
    options.ListenAnyIP(5000); // http://localhost:5000
});

// Add DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register Background Services
builder.Services.AddHostedService<FiveMinuteJob>();
builder.Services.AddHostedService<ContinuousInsertJob>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();

using Backend.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

//services
builder.Services.AddControllers();

string connectionString = builder.Configuration.GetConnectionString("Default") ?? throw new ArgumentNullException("connectionString is null");

builder.Services.AddDbContext<AppDBContext>(op=>op.UseSqlite(connectionString));

var app = builder.Build();
//ctrl p

//middlewares 
//a piece of code that runs between request and response 
//everytime an HTTP request runs, this middleware is going to run
//app.MapGet("/", () => "Hello World!");

app.MapControllers();

app.Run();

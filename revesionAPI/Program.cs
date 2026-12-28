using Microsoft.EntityFrameworkCore;
using revesionAPI.Context;
using revesionAPI.Mapping;
using revesionAPI.Repo.implementation;
using revesionAPI.Repo.@interface;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("deff")));
builder.Services.AddAutoMapper(typeof(AllProfiles));
builder.Services.AddScoped(typeof(IGeneric<>), typeof(Genericrepo<>));

builder.Services.AddScoped<IStaff, StaffRepo>();

builder.Services.AddScoped<IGuest, GuestRepo>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

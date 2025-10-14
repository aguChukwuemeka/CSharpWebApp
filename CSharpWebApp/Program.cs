using Microsoft.EntityFrameworkCore;
using WebAppAPI.Data;
using WebAppAPI.Mappings;
using WebAppAPI.Repository;
using WebAppAPI.Repository.Interface;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSwaggerUI", policy =>
    {
        policy
            .WithOrigins("https://localhost:7236")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});


string errorMessage = "Connection string 'DefaultConnection' not found." +
                      "Please add it to appsettings.json under 'ConnectionStrings'.";

builder.Services.AddDbContext<WebApiDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")
                         ?? throw new InvalidOperationException(errorMessage));
});

builder.Services.AddScoped<IRegionRepository, SqlRegionRepository>();
builder.Services.AddAutoMapper(cfg => { }, typeof(AutoMappingProfiles));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowSwaggerUI");
app.UseAuthorization();
app.MapControllers();
app.Run();
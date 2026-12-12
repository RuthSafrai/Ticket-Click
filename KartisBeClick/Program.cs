using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
//builder.Services.AddScoped<IBll.IJewelry, Bll.jewelry>();
//builder.Services.AddScoped<Dal.IDal.IJewerly, Dal.Jewerly>();
builder.Services.AddDbContext<DAL.models.KartisBeClickContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("HomeConnection")).LogTo(Console.WriteLine));

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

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

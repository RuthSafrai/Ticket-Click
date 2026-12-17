using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// רישום שירותים ב-container

builder.Services.AddControllers();

// הזרקת תלויות (DI): ממשק -> מחלקה, מופע אחד לכל בקשת HTTP (Scoped)
builder.Services.AddScoped<IBLL.IEvent, BLL.Event>();
builder.Services.AddScoped<DAL.IDAL.IEvent, DAL.Event>();
builder.Services.AddScoped<IBLL.IOrder, BLL.Order>();
builder.Services.AddScoped<DAL.IDAL.IOrder, DAL.Order>();
builder.Services.AddDbContext<DAL.models.KartisBeClickContext>(options =>
    options.UseLazyLoadingProxies()
           .UseSqlServer(builder.Configuration.GetConnectionString("HomeConnection"))
           .LogTo(Console.WriteLine));
// הגדרת Swagger/OpenAPI: https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var app = builder.Build();

// הגדרת ה-pipeline של בקשות HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

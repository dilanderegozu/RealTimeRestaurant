using Microsoft.EntityFrameworkCore;
using RealTimeRestaurant.WebApi.Context;
using RealTimeRestaurant.WebApi.Hubs;
using RealTimeRestaurant.WebApi.Services.CategoryServices;
using RealTimeRestaurant.WebApi.Services.OrderService;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.


// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddScoped<ICategoryService,CategoryService>();
builder.Services.AddScoped<IOrderService ,OrderService>();
builder.Services.AddDbContext<OrderContext>(options =>
{
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("PostgreSqlConnection"));
});


builder.Services.AddControllers();
builder.Services.AddSignalR();
builder.Services.AddCors(options =>
{
    options.AddPolicy("SignalRPolicy", policy =>
    {
        policy.WithOrigins("https://localhost:7263")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});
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
app.UseCors("SignalRPolicy");
app.MapControllers();
app.MapHub<OrderHub>("/orderhub");
app.Run();
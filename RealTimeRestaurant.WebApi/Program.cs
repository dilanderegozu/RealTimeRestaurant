using Microsoft.EntityFrameworkCore;
using RealTimeRestaurant.WebApi.Context;
using RealTimeRestaurant.WebApi.Services.CategoryServices;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.


// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddScoped<ICategoryService,CategoryService>();
builder.Services.AddDbContext<OrderContext>(options =>
{
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("PostgreSqlConnection"));
});


builder.Services.AddControllers();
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
using Microsoft.EntityFrameworkCore;
using ShoppingListAPI.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ShoppingListContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ShoppingListContext")
        ?? throw new InvalidOperationException("Connection string 'ShoppingListContext' not found.")));

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

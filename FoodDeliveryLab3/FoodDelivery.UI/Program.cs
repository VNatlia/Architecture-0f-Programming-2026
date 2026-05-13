using FoodDelivery.IoC;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

DependencyContainer.RegisterServices(builder.Services);

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Menu}/{action=Index}/{id?}");

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<FoodDelivery.DAL.AppDbContext>();
    dbContext.Database.EnsureCreated();
}

app.Run();
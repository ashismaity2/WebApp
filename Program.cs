using Microsoft.EntityFrameworkCore;
using WebApp.Data;
using WebApp.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Session support for cart
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();

    if (!db.Products.Any())
    {
        db.Products.AddRange(new[]
        {
            new Product { Name = "Apple", Price = 0.99m },
            new Product { Name = "Orange", Price = 1.29m },
            new Product { Name = "Banana", Price = 0.59m }
        });
        db.SaveChanges();
    }
    if (!db.Inventories.Any())
{
    db.Inventories.AddRange(new[]
    {
        new Inventory { ProductId = db.Products.First(p => p.Name=="Apple").Id, Quantity = 100 },
        new Inventory { ProductId = db.Products.First(p => p.Name=="Orange").Id, Quantity = 50 },
        new Inventory { ProductId = db.Products.First(p => p.Name=="Banana").Id, Quantity = 80 }
    });
    db.SaveChanges();
}
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseSession();

app.UseAuthorization();
app.MapRazorPages();
app.Run();
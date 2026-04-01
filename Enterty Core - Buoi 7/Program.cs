using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Enterty_Core___Buoi_7.Data;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<Enterty_Core___Buoi_7Context>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Enterty_Core___Buoi_7Context") ?? throw new InvalidOperationException("Connection string 'Enterty_Core___Buoi_7Context' not found.")));

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();

using Microsoft.EntityFrameworkCore;
using Tiendita_biker.Data;
using Tiendita_biker.Repositories;

var builder = WebApplication.CreateBuilder(args);




builder.Services.AddScoped<ProductoRepository>();
builder.Services.AddScoped<SalidaRepository>();
builder.Services.AddScoped<DetalleVentaRepository>();
builder.Services.AddScoped<VentaRepository>();
builder.Services.AddScoped<EntradaRepository>();
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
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

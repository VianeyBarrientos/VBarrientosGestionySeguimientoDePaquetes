using DL;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);

//CONEXION 
var conString = builder.Configuration.GetConnectionString("VbarrientosGestionySeguimientoDePaquetes");
builder.Services.AddDbContext<VbarrientosGestionySeguimientoDePaquetesContext>(options => options.UseSqlServer(conString));


builder.Services.AddScoped<BL.Categoria>();
builder.Services.AddScoped<BL.SubCategoria>();
builder.Services.AddScoped<BL.Producto>();
builder.Services.AddScoped<BL.Sucursal>();
builder.Services.AddScoped<BL.ProductoSucursal>();

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

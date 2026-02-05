using ERP_SYSTEM.Modules;
using ERP_SYSTEM.Repositories;
using ERP_SYSTEM.Services;
using ERP_SYSTEM.UnitOfWork;
using Microsoft.Data.SqlClient;
using System.Data;

var builder = WebApplication.CreateBuilder(args);

// Tambahkan controller dengan views
builder.Services.AddControllersWithViews();

// --- Database Connection ---
builder.Services.AddTransient<IDbConnection>(sp =>
{
    var conn = new SqlConnection(builder.Configuration.GetConnectionString("DefaultConnection"));
    conn.Open();
    return conn;
});

// --- UnitOfWork ---
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// --- Repository ---
builder.Services.AddScoped<GenericRepository>();

// --- Module ---
builder.Services.AddScoped<ItemModule>();

// --- Service ---
builder.Services.AddScoped<ItemService>();

var app = builder.Build();

// --- Middleware ---
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// --- Routing ---
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Item}/{action=Index}/{id?}"
);

app.Run();

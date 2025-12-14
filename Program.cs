using Microsoft.AspNetCore.Mvc;
using KINReservation.Web.Services;
using Microsoft.EntityFrameworkCore;
using KINReservation.Web.Data;
using KINReservation.Web;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.AspNetCore.Mvc.Routing;

var builder = WebApplication.CreateBuilder(args);

// Ajout des services au conteneur.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddSingleton<EmailService>();
builder.Services.AddSingleton<PdfGeneratorService>();
builder.Services.AddSingleton<FileService>();

builder.Services.AddControllersWithViews(options =>
{
    // Configuration pour le support des Areas
    options.Conventions.Add(new AreaControllerRouteConvention());
});

// NE PAS enregistrer IWebHostEnvironment comme singleton ici
// il est fourni par le runtime via app.Environment.

var app = builder.Build();

// Configuration du pipeline de requêtes HTTP.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Configuration des routes pour les Areas
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Accueil}/{action=Index}/{id?}"
);

// Route par défaut pour l'interface Client (Site Vitrine)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Accueil}/{action=Index}/{id?}");

app.Run();

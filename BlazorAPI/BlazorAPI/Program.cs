using BlazorAPI.Components;
using BlazorAPI.Data;
using Microsoft.EntityFrameworkCore;
using BlazorAPI.Controllers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveWebAssemblyComponents();

//přidání služby DbContext pro práci s databází pomocí Entity Framework Core, konkrétně s SQL Serverem uvedeným v konfiguračním souboru appsettings.json
builder.Services.AddDbContext<ToDoDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("SqlServer")));

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

builder.Services.AddHttpClient(); //přidání služby HttpClient pro provádění HTTP požadavků na klientské straně
builder.Services.AddScoped(sp =>
new HttpClient {
   BaseAddress = new Uri("https://localhost:7132/") // konfigurace základní adresy pro HTTP požadavky na lokále pro vývojové účely
});



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(BlazorAPI.Client._Imports).Assembly);

app.Services
    .CreateScope()
    .ServiceProvider
    .GetRequiredService<ToDoDbContext>()
    .Database
    .Migrate(); //aplikování všech neaplikovaných migrací do databáze při spuštění aplikace

app.MapMissionEndpoints();

app.Run();

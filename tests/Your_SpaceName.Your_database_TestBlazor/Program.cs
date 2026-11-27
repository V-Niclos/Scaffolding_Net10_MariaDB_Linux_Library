using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microting.EntityFrameworkCore.MySql;
using Your_SpaceName.Data.Your_database_test.Context;
using Your_SpaceName.Your_database_TestBlazor.Components;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

//------------------------------------------
//------------------------------------------
var Your_database_testConnection = builder.Configuration.GetConnectionString("ConnectionYour_database_test")
    ?? throw new InvalidOperationException("Connection string 'ItisConnection' not found.");
var serverVersion = ServerVersion.AutoDetect(Your_database_testConnection);
Console.WriteLine($"Connection string = {Your_database_testConnection} {Environment.NewLine}  version: {serverVersion}");
builder.Services.AddDbContextFactory<Context_database_test>(options => options.UseMySql(Your_database_testConnection, serverVersion));
//------------------------------------------
//------------------------------------------

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

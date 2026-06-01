using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using SilverTongue;
using SilverTongue.Services;
using MudBlazor.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

// Add LocalStorageService
builder.Services.AddScoped<LocalStorageService>();

// Add ProgressService
builder.Services.AddScoped<ProgressService>();

// Add AutoSaveService
builder.Services.AddScoped<AutoSaveService>();

// Add BookmarkService
builder.Services.AddScoped<BookmarkService>();

// Add ProgressStatsService
builder.Services.AddScoped<ProgressStatsService>();

// Add MudBlazor services
builder.Services.AddMudServices();

await builder.Build().RunAsync();

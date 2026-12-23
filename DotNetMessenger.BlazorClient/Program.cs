using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using DotNetMessenger.BlazorClient;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Configuration;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.Configure<ConnectOptions>(builder.Configuration.GetSection("ConnectionConfiguration"));
// builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("http://138.16.183.198:5166/") }); // потом крч надо будет поменять везде HttpClient и убрать http... с портом, оставить только путь
builder.Services.AddScoped(sp => new HttpClient());
// builder.Services.AddScoped<User>();

await builder.Build().RunAsync();

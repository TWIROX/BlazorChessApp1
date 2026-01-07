using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.DependencyInjection;
using BlazorChessApp1.Client.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddSingleton<MoveCountService>();
builder.Services.AddSingleton<GameStateService>();

await builder.Build().RunAsync();

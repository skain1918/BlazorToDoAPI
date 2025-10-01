using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddScoped(sp =>
new HttpClient {
    BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) // konfigurace základní adresy pro HTTP stejné jako v serverové části
});


await builder.Build().RunAsync();

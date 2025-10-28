using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using UTS_72230635.Shared.Services;
using UTS_72230635.Web.Client.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

// Add device-specific services used by the UTS_72230635.Shared project
builder.Services.AddSingleton<IFormFactor, FormFactor>();

await builder.Build().RunAsync();

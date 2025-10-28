using Microsoft.AspNetCore.Cors.Infrastructure;
using UTS_72230635.Shared.Services;
using UTS_72230635.Shared.DTO;
using UTS_72230635.Web.Components;
using UTS_72230635.Web.Services;

var builder = WebApplication.CreateBuilder(args);



// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("https://localhost:7103/") // ganti sesuai port API backend kamu
});
builder.Services.AddScoped<ITrainerService, TrainerService>();
builder.Services.AddScoped<ICourseService, CourseService>();
// Daftarkan service dari Shared

// Add device-specific services used by the UTS_72230635.Shared project
builder.Services.AddSingleton<IFormFactor, FormFactor>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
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
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(
        typeof(UTS_72230635.Shared._Imports).Assembly,
        typeof(UTS_72230635.Web.Client._Imports).Assembly);

app.Run();

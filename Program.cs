using Syncfusion.Blazor;
using Validation_GridDialogTemplate.Components;

var builder = WebApplication.CreateBuilder(args);

// Add Syncfusion license key: Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("Add your license key here");
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddSyncfusionBlazor();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseAntiforgery();
app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

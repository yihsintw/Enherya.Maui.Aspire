using Aspire.Hosting;

var builder = DistributedApplication.CreateBuilder(args);

var webApi = builder.AddProject<Projects.EnheryaWebApi>("enheryawebapi");

//builder.AddProject<Projects.Enherya_Maui>("EnheryaMaui")
//    .WithReference(webApi);



builder.AddMobileProject(
        "EnheryaMaui",
        "../Enherya.Maui",
        "AspireAppSettings.g.cs",
        "../Enherya.Maui.csproj.ClientStub.disabled/Enherya.Maui.csproj.ClientStub.csproj")
     .WithReference(webApi);

//builder.AddProject("EnheryaMaui", "../Enherya.Maui/Enherya.Maui.csproj")
//    .WithReference(webApi);


// No changes needed here unless you are trying to reference ASP.NET Core runtime packs from the MAUI project.
// Ensure EnheryaMaui does not reference Microsoft.AspNetCore.App or use ASP.NET Core-specific APIs.
// add note
builder.Build().Run();

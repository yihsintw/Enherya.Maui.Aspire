<<<<<<< HEAD
dotnet publish "/Users/liny/Documents/Projects/Repos/Enherya.Maui.Aspire/Enherya.Maui/Enherya.Maui.csproj" -f net10.0-ios -c Release -p:ArchiveOnBuild=true -p:RuntimeIdentifier=ios-arm64 -p:CodesignKey="Apple Distribution: Yihsin Lin (SQA8YJ6C5X)" -p:CodesignProvision="EnhDistProfile20250605"
=======
--publish
dotnet publish "/Users/liny/Documents/Projects/Repos/Enherya.Maui.Aspire/Enherya.Maui/Enherya.Maui.csproj" -f net10.0-ios -c debug -p:ArchiveOnBuild=true -p:RuntimeIdentifier=ios-arm64 -p:PlatformTarget=arm64 -p:CodesignKey="Apple Distribution: Yihsin Lin (SQA8YJ6C5X)" -p:CodesignProvision="EnhDistProfile20250605"
--run 
    dotnet run --project "/Users/liny/Documents/Projects/Repos/Enherya.Maui.Aspire/Enherya.Maui/Enherya.Maui.csproj" -c release -f net10.0-ios -p:PlatformTarget=arm64 -p:ArchiveOnBuild=true -p:RuntimeIdentifier=ios-arm64


>>>>>>> d87782b (init update)

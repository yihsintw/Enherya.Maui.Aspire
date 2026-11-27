# syntax=docker/dockerfile:1.4
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS clientapp
WORKDIR /app
EXPOSE 9035
COPY . .
ENTRYPOINT ["dotnet", "EnheryaWebApi.dll"]

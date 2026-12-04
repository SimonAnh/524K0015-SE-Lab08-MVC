FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY Directory.Build.props ./
COPY Lab08/Lab8Mvc/Lab8Mvc.csproj Lab08/Lab8Mvc/
RUN dotnet restore Lab08/Lab8Mvc/Lab8Mvc.csproj
COPY Lab08/Lab8Mvc/ Lab08/Lab8Mvc/
RUN dotnet publish Lab08/Lab8Mvc/Lab8Mvc.csproj -c Release -o /app/publish --no-restore
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
COPY --from=build /app/publish .
USER app
ENTRYPOINT ["dotnet","Lab8Mvc.dll"]

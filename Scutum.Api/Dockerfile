#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:8.0
 
WORKDIR /app
 
COPY --from=build-env /app .
 
ENV TZ=Asia/Shanghai
 
CMD ["dotnet", "Scutum.Api.dll"]

# 构建上下文必须为解决方案根目录 Scutum.DECA.Backend
# 示例: docker build -f Scutum.Api/Dockerfile -t scutum-api:latest .

# ---- build ----
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY Directory.Packages.props ./
COPY Scutum2.DECA.Backend.sln ./
COPY Scutum.Api/Scutum.Api.csproj Scutum.Api/
COPY Scutum.Core/Scutum.Core.csproj Scutum.Core/
COPY Scutum.Service/Scutum.Service.csproj Scutum.Service/
COPY Scutum.IService/Scutum.IService.csproj Scutum.IService/
COPY Scutum.Data.Models/Scutum.Data.Models.csproj Scutum.Data.Models/
COPY Scutum.Data.Dtos/Scutum.Data.Dtos.csproj Scutum.Data.Dtos/
COPY Scutum.IIoT/Scutum.IIoT.csproj Scutum.IIoT/
COPY Scutum.Alarming/Scutum.Alarming.csproj Scutum.Alarming/
COPY Scutum.AdapterDb/Scutum.AdapterDb.csproj Scutum.AdapterDb/
COPY Scutum.Exceptions/Scutum.Exceptions.csproj Scutum.Exceptions/
COPY Scutum.Events/Scutum.Events.csproj Scutum.Events/

RUN dotnet restore Scutum.Api/Scutum.Api.csproj

COPY . .
RUN dotnet publish Scutum.Api/Scutum.Api.csproj -c Release -o /app/publish --no-restore /p:UseAppHost=false

# ---- runtime ----
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

RUN apt-get update \
    && apt-get install -y --no-install-recommends tzdata \
    && rm -rf /var/lib/apt/lists/*

ENV TZ=Asia/Shanghai \
    ASPNETCORE_ENVIRONMENT=Production \
    DOTNET_RUNNING_IN_CONTAINER=true

COPY --from=build /app/publish .

RUN mkdir -p /app/Upload /app/Log

# HTTP API + 进程内 MQTT Broker
EXPOSE 10086 12089

ENTRYPOINT ["dotnet", "Scutum.Api.dll"]

# Image chạy Backend AGVS trên VPS (docker compose -f deploy/docker-compose.prod.yml).
# Build: docker build -t agvs-api .   — không chứa bí mật, mọi cấu hình đặt bằng biến môi trường.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY global.json Directory.Build.props AGVS.slnx ./
COPY src/AGVS.DAL/AGVS.DAL.csproj src/AGVS.DAL/
COPY src/AGVS.BLL/AGVS.BLL.csproj src/AGVS.BLL/
COPY src/AGVS.API/AGVS.API.csproj src/AGVS.API/
RUN dotnet restore src/AGVS.API/AGVS.API.csproj
COPY src/ src/
RUN dotnet publish src/AGVS.API/AGVS.API.csproj -c Release -o /app --no-restore /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app .
# Gói phát hành (BE-07), PDF giáo trình và model phương tiện lưu ở volume riêng, không nằm trong image
RUN mkdir -p /data/releases /data/manuals /data/vehicle-models && chown -R app:app /data
USER app
ENV ASPNETCORE_URLS=http://+:8080 \
    ASPNETCORE_ENVIRONMENT=Production \
    Releases__Root=/data/releases \
    Manuals__Root=/data/manuals \
    VehicleModels__Root=/data/vehicle-models
EXPOSE 8080
ENTRYPOINT ["dotnet", "AGVS.API.dll"]

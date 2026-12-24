# Build
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Só os .csproj primeiro: o restore fica em cache enquanto os pacotes não mudarem.
COPY Aliance.API/Aliance.API.csproj                         Aliance.API/
COPY Aliance.Application/Aliance.Application.csproj         Aliance.Application/
COPY Aliance.Domain/Aliance.Domain.csproj                   Aliance.Domain/
COPY Aliance.Infrastructure/Aliance.Infrastructure.csproj   Aliance.Infrastructure/
RUN dotnet restore Aliance.API/Aliance.API.csproj

COPY . .
RUN dotnet publish Aliance.API/Aliance.API.csproj -c Release -o /out --no-restore

# Runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build /out .

# Chaves que assinam os links de convite e de senha: ficam em volume para valerem após um novo deploy.
RUN mkdir -p /home/app/.aspnet/DataProtection-Keys && chown -R app:app /home/app/.aspnet

USER app
EXPOSE 8080

# A imagem não traz curl nem wget.
HEALTHCHECK --interval=30s --timeout=5s --start-period=60s --retries=3 \
  CMD ["bash", "-c", "exec 3<>/dev/tcp/127.0.0.1/8080 && printf 'GET /health HTTP/1.0\\r\\nHost: localhost\\r\\n\\r\\n' >&3 && grep -q '200 OK' <&3"]

ENTRYPOINT ["dotnet", "Aliance.API.dll"]

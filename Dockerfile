# Bước 1: biên dịch
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY NhaTroManagement.csproj ./
RUN dotnet restore NhaTroManagement.csproj
COPY . .
RUN dotnet publish NhaTroManagement.csproj -c Release -o /app --no-restore

# Bước 2: chạy
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .

# Máy chủ chạy giờ UTC, ứng dụng dùng giờ Việt Nam
ENV TZ=Asia/Ho_Chi_Minh
# Nhận đúng https khi đứng sau proxy của nhà cung cấp
ENV ASPNETCORE_FORWARDEDHEADERS_ENABLED=true

USER $APP_UID
# Nhà cung cấp truyền cổng qua biến PORT
ENTRYPOINT ["sh", "-c", "ASPNETCORE_HTTP_PORTS=${PORT:-8080} exec dotnet NhaTroManagement.dll"]

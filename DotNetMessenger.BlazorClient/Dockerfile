ARG REGISTRY=mcr.microsoft
ARG TLD=com
FROM ${REGISTRY}.${TLD}/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["DotNetMessenger.BlazorClient/DotNetMessenger.BlazorClient.csproj", "DotNetMessenger.BlazorClient/"]
RUN dotnet restore "DotNetMessenger.BlazorClient/DotNetMessenger.BlazorClient.csproj"

COPY . .
WORKDIR "/src/DotNetMessenger.BlazorClient"
RUN dotnet publish "DotNetMessenger.BlazorClient.csproj" -c Release -o /app/publish

FROM nginx:alpine AS final
COPY --from=build /app/publish/wwwroot /usr/share/nginx/html
COPY DotNetMessenger.BlazorClient/nginx.conf /etc/nginx/nginx.conf
EXPOSE 80

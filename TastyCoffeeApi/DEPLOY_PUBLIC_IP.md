# Развертывание TastyCoffeeApi на сервере с белым IP

## Вариант без Docker

1. Опубликовать API:

```bash
dotnet publish TastyCoffeeApi/TastyCoffeeApi.csproj -c Release -o /opt/tastycoffee-api
```

2. Настроить переменные окружения:

```bash
export ASPNETCORE_ENVIRONMENT=Production
export ASPNETCORE_URLS=http://0.0.0.0:5000
export ConnectionStrings__TastyCoffeeDatabase='Server=localhost;Port=3306;Database=tastycoffee;User=tastycoffee_user;Password=CHANGE_ME;'
export Jwt__Key='CHANGE_ME_PRODUCTION_SECRET_KEY_32_CHARS_MINIMUM'
```

3. Запустить:

```bash
dotnet /opt/tastycoffee-api/TastyCoffeeApi.dll
```

## Вариант Docker

Если MySQL установлена на этом же сервере, но не в Docker, используется `host.docker.internal`:

```bash
docker compose -f docker-compose.api.yml up -d --build
```

API будет доступна по адресу:

```text
http://201.51.7.108:5000/
```

## Firewall

Открыть порт API:

```bash
sudo ufw allow 5000/tcp
```

MySQL наружу открывать не нужно, если API и БД находятся на одном сервере.

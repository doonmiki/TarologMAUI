# Таролог MAUI

Чат-приложение в тематике тарологии на .NET MAUI (MVVM). Вопрос пользователя отправляется в **Astrology API** ([GitHub: astro-api](https://github.com/astro-api)) — эндпоинт AI-расклада из трёх карт.

## API

| Параметр | Значение |
|----------|----------|
| Сервис | [Astrology API](https://astrology-api.io) |
| GitHub SDK | [astro-api/astroapi-go](https://github.com/astro-api/astroapi-go) |
| Документация | [api.astrology-api.io/rapidoc](https://api.astrology-api.io/rapidoc) |
| Эндпоинт | `POST /api/v3/tarot/reports/three-card` |
| Авторизация | `Authorization: Bearer {API_KEY}` |
| Бесплатный тариф | 50 запросов/месяц — [dashboard.astrology-api.io](https://dashboard.astrology-api.io) |

## Настройка

1. Получите API-ключ на [dashboard.astrology-api.io](https://dashboard.astrology-api.io).
2. Запустите приложение и нажмите **⚙** — вставьте ключ и сохраните.
3. Либо укажите ключ в `Resources/Raw/appsettings.json` (поле `ApiKey`).

## Запуск

```bash
dotnet build -f net10.0-windows10.0.19041.0
dotnet run -f net10.0-windows10.0.19041.0
```

## Структура проекта

```
TarologMAUI/
├── Configuration/       # appsettings, Preferences
├── Converters/          # XAML-конвертеры
├── Models/              # ChatMessage, TarotReportRequest
├── Services/            # HTTP-клиент Astrology API
├── ViewModels/          # ChatViewModel (MVVM)
├── Views/               # ChatPage
└── Resources/           # Стили, appsettings.json
```

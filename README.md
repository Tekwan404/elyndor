# Elyndor

Elyndor — мобильная MMORPG в формате Telegram Mini App. Текущий PvE vertical slice охватывает путь `Everfall → Eirwood Forest → охота → региональный босс → Ashen Highlands → подземелье → награда → экипировка`.

## Что уже работает

- две боевые локации: Eirwood Forest и Ashen Highlands;
- 32 обычных и элитных противника, два региональных босса и четыре противника подземелья;
- Sunken Rootvault из четырёх последовательных этапов с финальным боссом;
- пошаговый бой: обычная атака, рискованный Power Strike и Guard;
- три класса — воин, маг и лучник — с выбором при первом входе;
- по пять серверных навыков на класс: два стартовых и три на уровнях 3, 5 и 8;
- дерево навыков, боевые cooldown и development-only панель проверки;
- здоровье героя, поражение, восстановление, опыт, уровни, золото и loot;
- девять слотов экипировки, минимум два базовых предмета для каждого слота;
- серверная проверка прогресса, разблокировки локаций, боссов и подземелья;
- mobile-first интерфейс Vue для карты, боя, героя, инвентаря и данжа.
- пошаговое обучение и подсказка следующей цели на основе реального прогресса;
- журнал событий боя, сравнение и сортировка снаряжения, снятие и быстрая продажа;
- атомарная идемпотентная продажа трофеев и платное восстановление в городе.
- городской торговец со стартовым снаряжением и защищённой серверной покупкой.
- 87 классовых талантов: компактные базовые деревья и девять специализаций с взаимоисключающими путями и Keystone-узлами;
- серверные эффекты боя: кровотечение, горение, оглушение и регенерация, а также бесплатный первый сброс талантов;
- расходуемая мана мага и реальное уклонение от ответных атак.

Подробный статус и следующие этапы находятся в [ROADMAP.md](ROADMAP.md).

## Структура

- `src/Elyndor.Domain` — сущности, игровые правила и стабильные идентификаторы game data.
- `src/Elyndor.Application` — DTO и границы игровых use case.
- `src/Elyndor.Infrastructure` — EF Core, PostgreSQL, seed и игровые сценарии.
- `src/Elyndor.Api` — HTTP endpoints, auth boundary и обработка ошибок.
- `tests/Elyndor.Domain.Tests` — тесты игровых правил и критического игрового цикла.
- `frontend` — Vue 3, TypeScript и Vite Telegram Mini App.

Требования: .NET 10 SDK, Node.js 22+ и Docker с Compose.

## Локальный запуск

Самый простой способ — дважды нажать `start-elyndor.cmd`. Launcher запустит Docker Desktop при необходимости, PostgreSQL, API, frontend и временный HTTPS-туннель Cloudflare, если `cloudflared` установлен.

Ручной запуск:

1. Запустить PostgreSQL: `docker compose up -d --wait postgres`.
2. Восстановить локальные инструменты: `dotnet tool restore`.
3. Применить миграции: `dotnet ef database update --project src/Elyndor.Infrastructure --startup-project src/Elyndor.Api`.
4. Запустить API: `dotnet run --project src/Elyndor.Api` — `http://localhost:5080`.
5. В каталоге `frontend` выполнить `npm install`, затем `npm run dev` — `http://localhost:5173`.

В Development API создаёт локального героя Арин для запуска в обычном браузере. В Telegram frontend передаёт `Telegram.WebApp.initData`, а backend проверяет его HMAC-подпись и срок действия. Telegram user id из обычного клиентского поля не принимается.

Development-панель появляется отдельной вкладкой «Проверка». Её endpoints вообще не регистрируются вне Development окружения.

Bot token хранится вне репозитория:

```text
dotnet user-secrets set "Telegram:BotToken" "<BOT_TOKEN>" --project src/Elyndor.Api
```

В production используется `Telegram__BotToken`. Dev-auth отделён от production окружения.

## Проверки

```text
dotnet build Elyndor.slnx
dotnet test Elyndor.slnx
cd frontend
npm run typecheck
npm run build
```

Балансовые формулы находятся в `GameRules`, а контент — в воспроизводимом EF seed. Backend самостоятельно выбирает противника, рассчитывает урон и выдаёт награды. Транзакция, состояние боя и concurrency token защищают награду от повторной выдачи.

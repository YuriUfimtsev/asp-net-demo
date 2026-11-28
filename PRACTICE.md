# Совместная практика. Первый GET из PostgreSQL

Понадобятся .NET 10 SDK, запущенный Docker с Compose и браузер. Распакуйте архив. В терминале перейдите в каталог, где лежит папка `Helpdesk`. Рядом создадим собственное приложение `FirstWeb`. Готовый Helpdesk пригодится после первого запроса.

## 1. Создаём веб-проект

```powershell
dotnet new web -n FirstWeb -f net10.0 --no-https
cd FirstWeb
dotnet run --no-launch-profile -- --urls http://127.0.0.1:5089
```

Откройте [http://127.0.0.1:5089/](http://127.0.0.1:5089/) в браузере. Шаблон вернёт `Hello World!`. В терминале нажмите Ctrl+C, затем добавьте провайдер PostgreSQL.

```powershell
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL --version 10.0.2
```

Шаблон web даёт Kestrel, маршрутизацию, поддержку контроллеров и встроенный DI. Пакет Npgsql добавляет провайдер PostgreSQL и подтягивает EF Core. Для первого GET это единственный дополнительный пакет.

## 2. Запускаем PostgreSQL

Скопируйте из готового примера `compose.yaml` и каталог `db` в корень FirstWeb. В PowerShell:

```powershell
Copy-Item ../Helpdesk/compose.yaml .
Copy-Item ../Helpdesk/db . -Recurse
docker compose up -d --wait
docker compose ps
'TABLE "Tickets";' | docker compose exec -T db psql -U helpdesk -d helpdesk
```

Должна появиться строка «Нет доступа к почте». Контейнер слушает 5432 внутри, порт 55432 опубликован на 127.0.0.1. Скрипт db/init.sql создаёт таблицу и запись при первой инициализации тома PostgreSQL. Схема уже готова к чтению из C#.

## 3. Настраиваем EF Core

В `appsettings.json` внутри корневого объекта добавьте секцию. Сохраните запятую между соседними секциями.

```json
"Urls": "http://127.0.0.1:5089",
"ConnectionStrings": {
  "Helpdesk": "Host=127.0.0.1;Port=55432;Database=helpdesk;Username=helpdesk;Password=helpdesk_demo"
}
```

Создайте `HelpdeskDb.cs` рядом с Program.cs. DbSet соответствует таблице Tickets. Первичный ключ Id EF Core распознаёт по имени.

```csharp
using Microsoft.EntityFrameworkCore;

public sealed class Ticket
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public bool IsClosed { get; set; }
}

public sealed class HelpdeskDb(DbContextOptions<HelpdeskDb> options) : DbContext(options)
{
    public DbSet<Ticket> Tickets => Set<Ticket>();
}
```

## 4. Регистрируем контекст и HTTP-контроллеры

Замените содержимое `Program.cs`. До Build описываем, какие объекты нужны приложению. После Build публикуем маршруты контроллеров.

```csharp
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var connection = builder.Configuration.GetConnectionString("Helpdesk");
builder.Services.AddDbContext<HelpdeskDb>(options => options.UseNpgsql(connection));
builder.Services.AddControllers();

var app = builder.Build();
app.MapControllers();
app.Run();
```

Создайте `TicketsController.cs`. Входящий GET выберет метод List. ToListAsync выполнит запрос к PostgreSQL и прочитает строки. Проекция задаёт поля ответа.

```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("tickets")]
public sealed class TicketsController(HelpdeskDb db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(CancellationToken ct)
    {
        var tickets = await db.Tickets.OrderBy(t => t.Id)
            .Select(t => new { t.Id, t.Title, t.IsClosed })
            .ToListAsync(ct);
        return Ok(tickets);
    }
}
```

## 5. Открываем API из браузера

```powershell
dotnet run --no-launch-profile
```

Откройте [http://127.0.0.1:5089/tickets](http://127.0.0.1:5089/tickets) в браузере. На свежем томе ответ выглядит так:

```json
[{"id":1,"title":"Нет доступа к почте","isClosed":false}]
```

Откройте вкладку Network в инструментах разработчика, обновите вкладку и найдите GET /tickets со статусом 200. Во втором терминале из каталога FirstWeb откройте SQL-консоль:

```powershell
docker compose exec db psql -U helpdesk -d helpdesk
```

В psql выполните:

```sql
INSERT INTO "Tickets" ("Title") VALUES ('Не работает принтер');
```

Обновите вкладку. Вторая запись в JSON показывает, что контроллер действительно читает базу при каждом вызове. Команда `\q` завершает psql.

## 6. Переходим к полному демо

Остановите только веб-приложение FirstWeb через Ctrl+C. Оставьте PostgreSQL работать. Перейдите в `../Helpdesk` и выполните `dotnet run --no-launch-profile`. Оба приложения используют один адрес БД, поэтому в браузере по-прежнему видны обе записи. Полный пример добавляет POST с FluentValidation, чтение по id, middleware, лог и фоновую службу. В `requests.http` выполните POST, затем подставьте выданный id в GET. После занятия остановите .NET через Ctrl+C, перейдите в `../FirstWeb` и выполните `docker compose stop`.

Если соединиться с БД не удалось, сверьте три значения в compose.yaml и ConnectionStrings: имя базы, опубликованный порт и пароль. Изменение init.sql действует при инициализации нового тома. Существующие записи можно посмотреть и изменить в psql.

# FantasticBombastic — Fantastic Creatures Encyclopedia API

REST API для ведення енциклопедії фантастичних істот, побудований на **ASP.NET Core (.NET 10)** із дотриманням принципів **Clean Architecture**, **CQRS** (`MediatR`), валідації (`FluentValidation`), функціональної обробки результатів (`LanguageExt`) та персистентності в **PostgreSQL** (`EF Core`).

---

## Мапінг предметної області (Domain Mapping)

**Обрана тема:** Енциклопедія фантастичних істот (*Fantastic Creatures Encyclopedia*).

| Роль у вимогах | Сутність у коді | Таблиця в БД | Опис та зв'язки |
| :--- | :--- | :--- | :--- |
| **Main entity** | `Creature` | `creatures` | Фантастична істота (назва, опис, дата створення/оновлення, JSONB-атрибути, зв'язки зі світом і категоріями) |
| **Group entity** | `Category` | `categories` | Категорія класифікації істот (*Dragons*, *Forest Spirits*, *Aquatic Beasts* тощо) |
| **Link entity** | `CreatureCategory` | `creature_categories` | Проміжна таблиця зв'язку *багато-до-багатьох* зі складеним ключем `(creature_id, category_id)` |
| **Attachment entity** | `CreatureImage` | `creature_images` | Прикріплене зображення істоти (метадані в БД та файл у локальному сховищі `{creatureId}/{imageId}{extension}`) |
| **Attributes (Value Object 1)** | `CreatureAttributes` | `creatures.attributes` (`jsonb`) | Характеристики істоти: `DangerLevel`, `AverageLifespanYears`, `WeightKg`, `IsMagical`, `HabitatNotes` |
| **Second Aggregate** *(додатково)* | `Realm` | `realms` | Світ / вимір проживання істот (зв'язок *один-до-багатьох* з `Creature`, заборона видалення `Restrict`) |
| **Attributes (Value Object 2)** *(додатково)* | `RealmAttributes` | `realms.attributes` (`jsonb`) | Характеристики світу: `Climate`, `MagicDensity`, `IsAccessibleToHumans` |
| **Child Entity** *(додатково)* | `LoreRecord` | `lore_records` | Польові нотатки дослідників про конкретну істоту (*один-до-багатьох* з `Creature`, каскадне видалення) |

---

## Основні ендпоінти API

| Ресурс | Методи та маршрути | Опис |
| :--- | :--- | :--- |
| **Creatures** | `GET /creatures`, `GET /creatures/{id}`, `POST /creatures`, `PUT /creatures`, `DELETE /creatures/{id}` | CRUD істот, query-фільтрація (`search`, `categoryId`, `realmId`, `isMagical`), транзакційна ресинхронізація категорій та сповіщення при створенні |
| **CreatureImages** | `GET /creatures/{creatureId}/images`, `POST /creatures/{creatureId}/images`, `DELETE /creatures/{creatureId}/images/{imageId}` | Завантаження (`multipart/form-data`), перегляд та видалення зображень істоти |
| **Categories** | `GET /categories`, `GET /categories/{id}`, `POST /categories`, `PUT /categories`, `DELETE /categories/{id}` | Управління категоріями (заборона видалення при наявності прив'язаних істот — `409 Conflict`) |
| **Realms** | `GET /realms`, `GET /realms/{id}`, `POST /realms`, `PUT /realms`, `DELETE /realms/{id}` | Управління світами проживання та їхніми JSONB-атрибутами (заборона видалення при наявності істот — `409 Conflict`) |
| **LoreRecords** | `GET /creatures/{creatureId}/records`, `POST /creatures/{creatureId}/records`, `DELETE /creatures/{creatureId}/records/{recordId}` | Польові нотатки дослідників для конкретної істоти |

---

## Локальний запуск API

### Передумови
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (запущений контейнерний рушій)

### Кроки запуску
1. **Запустити базу даних PostgreSQL у Docker:**
   ```bash
   docker compose up -d
   ```
2. **Запустити Web API (міграції EF Core застосуються автоматично під час старту):**
   ```bash
   dotnet run --project src/Api
   ```
3. **Відкрити документацію Swagger UI:**
   Після запуску через `dotnet run --project src/Api` відкрийте `http://localhost:5189/swagger`. Якщо профіль запуску або порт змінено, використайте адресу з повідомлення `Now listening on` у консолі та додайте `/swagger`.

---

## Запуск інтеграційних тестів

Інтеграційні тести побудовані на **xUnit**, **WebApplicationFactory**, **FluentAssertions** та **Testcontainers.PostgreSql**. Під час запуску автоматично піднімається ізольований Docker-контейнер PostgreSQL, тому локально запущена БД не потрібна.

1. Переконайтеся, що **Docker** запущений.
2. Виконайте в корені рішення команду:
   ```bash
   dotnet test
   ```
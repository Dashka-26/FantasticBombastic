# PROJECT_RULES.md — Регламент та технічна специфікація проєкту «Енциклопедія фантастичних істот» (`FantasticBombastic`)

> **ІНСТРУКЦІЯ ДЛЯ ШІ-АГЕНТІВ (SYSTEM CONTEXT):**
> Цей файл є єдиним джерелом істини (Single Source of Truth) для генерації, рефакторингу та перевірки коду в проєкті `FantasticBombastic`.
> **Категорично заборонено:**
> 1. Використовувати Minimal APIs (тільки ASP.NET Core Controllers).
> 2. Використовувати сирий `Guid` для ідентифікаторів сутностей у `Domain`, `Infrastructure`, інтерфейсах `I...Queries` / `I...Repository` та внутрішній логіці обробників (сирий `Guid` дозволений лише у DTO, параметрах маршруту/query в контролерах та властивостях вхідних команд MediatR для валідації у FluentValidation з негайною конвертацією у типізований `record`-ідентифікатор всередині `Handle`).
> 3. Створювати класи MediatR-запитів (`Get...Query : IRequest<...>`) для читання даних — `GET`-ендпоінти в контролерах викликають інтерфейси `I...Queries` напряму, а MediatR (`ISender`) використовується виключно для операцій запису (`Command`).
> 4. Використовувати `null` замість `Option<T>` або кидати бізнес-винятки (`throw`) замість повернення `Either<TError, TResult>`.
> 5. Додавати атрибути валідації (`[Required]`, `[MaxLength]` тощо) у DTO в шарі `Api` (уся валідація живе у `FluentValidation` в шарі `Application`).
> 6. Використовувати `try/catch`, `if (x is null)` або `if (id == Guid.Empty)` у контролерах шару `Api`.
> 7. Підключати EF Core InMemory provider у тестах (тільки `Testcontainers.PostgreSql`).
> 8. Оновлювати `LanguageExt.Core` до версії `5.x` (використовувати виключно гілку `4.4.9`).

---

## 1. Загальна інформація, середовище розробки та стек

* **Назва рішення (Solution) та репозиторію:** `FantasticBombastic`
* **Тема:** Енциклопедія фантастичних істот (*Fantastic Creatures Encyclopedia*)
* **Назва бази даних для локальної розробки:** `fantastic-bombastic-db`
* **Команда та IDE:**
   * Учасники: **Дар'я** (робоча гілка `daria`) та **Назар** (робоча гілка `nazar`).
   * Середовище розробки: **JetBrains Rider** (обоє учасників працюють у Rider; у `.gitignore` обов'язково виключені службові файли `.idea/`, `*.DotSettings.user`, `bin/`, `obj/`).
   * Для ручного тестування API використовується вбудований HTTP-клієнт Rider (`.http` файли у `src/Api/`) або OpenAPI/Swagger UI.

**Обов'язковий технологічний стек та версії пакетів:**
* **Runtime:** `.NET 10`
* **Web:** ASP.NET Core Controllers
* **CQRS / Mediator:** `MediatR` (`12.x` без ліцензійного ключа або `14.2.0` з ігноруванням попередження про ключ у логах)
* **Validation:** `FluentValidation` + `FluentValidation.DependencyInjectionExtensions` (`12.1.1`)
* **Functional Types:** `LanguageExt.Core` (`4.4.9`) — `Option<T>`, `Either<L, R>`, `Unit`
* **Database & ORM:** PostgreSQL (у Docker), `Microsoft.EntityFrameworkCore` (`10.0.x`), `Npgsql.EntityFrameworkCore.PostgreSQL` (`10.0.x`), `EFCore.NamingConventions` (`10.0.1`)
* **API Docs:** OpenAPI + Swagger UI (`Swashbuckle.AspNetCore`) або Scalar, увімкнений у `Development`
* **Integration Testing:** `xUnit` (`2.9.3`), `Microsoft.AspNetCore.Mvc.Testing` (`10.0.x`), `Testcontainers.PostgreSql` (`4.16.0`), `FluentAssertions` (`8.x`)

---

## 2. Мапінг предметної області на вимоги проєкту

| Роль у вимогах | Сутність / тип у коді | Призначення в домені |
| :--- | :--- | :--- |
| **Main entity** | `Creature` | Фантастична істота (головний запис енциклопедії) |
| **Group entity** | `Category` | Класифікація / категорія істоти (*Дракони*, *Духи лісу*, *Водні істоти*) |
| **Link entity** | `CreatureCategory` | Проміжна таблиця зв'язку *багато-до-багатьох* (`CreatureId + CategoryId`) |
| **Attachment entity** | `CreatureImage` | Прикріплене зображення істоти (метадані в БД + файл у локальному сховищі) |
| **Attributes (Value Object 1)** | `CreatureAttributes` | Характеристики істоти, збережені як єдина колонка `jsonb` |
| **Second Aggregate** | `Realm` | Світ / вимір проживання істот (зв'язок *один-до-багатьох* з `Creature`) |
| **Attributes (Value Object 2)** | `RealmAttributes` | Характеристики світу, збережені як єдина колонка `jsonb` |
| **Child Entity** | `LoreRecord` | Польові нотатки дослідників про конкретну істоту (*один-до-багатьох* з `Creature`) |

---

## 3. Архітектура та структура каталогів

**Правило залежностей між проєктами:**
* `Domain` $\rightarrow$ не посилається ні на що (жодних зовнішніх NuGet-пакетів).
* `Application` $\rightarrow$ посилається тільки на `Domain`.
* `Infrastructure` $\rightarrow$ посилається на `Application` та `Domain`.
* `Api` $\rightarrow$ посилається на `Application` та `Infrastructure`.
* `Tests.Data` $\rightarrow$ посилається на `Domain`.
* `Tests.Common` $\rightarrow$ посилається на `Api`.
* `Api.Tests.Integration` $\rightarrow$ посилається на `Tests.Common` та `Tests.Data`.

```text
FantasticBombastic/
├── FantasticBombastic.sln
├── docker-compose.yml
├── PROJECT_RULES.md
├── README.md
├── .gitignore
├── src/
│   ├── Domain/
│   │   ├── Creatures/          # Creature.cs, CreatureId.cs, CreatureAttributes.cs, CreatureCategory.cs
│   │   ├── CreatureImages/     # CreatureImage.cs, CreatureImageId.cs
│   │   ├── Categories/         # Category.cs, CategoryId.cs
│   │   ├── Realms/             # Realm.cs, RealmId.cs, RealmAttributes.cs
│   │   └── LoreRecords/        # LoreRecord.cs, LoreRecordId.cs
│   ├── Application/
│   │   ├── Common/
│   │   │   ├── Behaviours/     # ValidationBehaviour.cs
│   │   │   └── Interfaces/
│   │   │       ├── Queries/    # ICreatureQueries, ICategoryQueries, IRealmQueries, ILoreRecordQueries, ICreatureImageQueries
│   │   │       ├── Repositories/# ICreatureRepository, ICategoryRepository, IRealmRepository, ILoreRecordRepository, ICreatureImageRepository
│   │   │       └── Services/   # INotificationService.cs, IFileStorageService.cs
│   │   ├── Creatures/          # Commands/ (Create, Update, Delete + Validators), Exceptions/
│   │   ├── CreatureImages/     # Commands/ (Upload, Delete + Validators), Exceptions/
│   │   ├── Categories/         # Commands/ (Create, Update, Delete + Validators), Exceptions/
│   │   ├── Realms/             # Commands/ (Create, Update, Delete + Validators), Exceptions/
│   │   ├── LoreRecords/        # Commands/ (Create, Delete + Validators), Exceptions/
│   │   └── ConfigureApplicationServices.cs
│   ├── Infrastructure/
│   │   ├── Persistence/
│   │   │   ├── Configurations/ # Окремий IEntityTypeConfiguration<T> на кожну сутність
│   │   │   ├── Converters/     # DateTimeUtcConverter.cs (та конвертери типізованих ID)
│   │   │   ├── Migrations/     # Згенеровані міграції EF Core
│   │   │   ├── Repositories/   # Реалізації репозиторіїв та запитів
│   │   │   ├── ApplicationDbContext.cs
│   │   │   ├── ApplicationDbContextInitialiser.cs
│   │   │   └── ConfigurePersistenceServices.cs
│   │   ├── Services/           # FileStorageService.cs, NotificationService.cs
│   │   ├── Settings/           # StorageSettings.cs (strongly-typed конфігурація)
│   │   └── ConfigureInfrastructureServices.cs
│   └── Api/
│       ├── Controllers/        # CreaturesController, CategoriesController, RealmsController, LoreRecordsController, CreatureImagesController
│       ├── Dtos/               # Рекорди запитів і відповідей з методом FromDomainModel(...)
│       ├── Modules/
│       │   ├── Errors/         # *ErrorFactory.cs для кожного агрегату + ValidationExceptionFilter.cs
│       │   ├── DbModule.cs
│       │   └── SetupModule.cs
│       ├── requests.http       # Колекція HTTP-запитів для тестування в JetBrains Rider
│       ├── appsettings.json
│       ├── appsettings.Development.json
│       ├── appsettings.Test.json
│       └── Program.cs          # Містить public partial class Program { }
└── tests/
    ├── Tests.Common/           # IntegrationTestWebFactory.cs, BaseIntegrationTest.cs, TestNotificationService.cs
    ├── Tests.Data/             # CreaturesTestData.cs, CategoriesTestData.cs, RealmsTestData.cs, LoreRecordsTestData.cs
    └── Api.Tests.Integration/  # Класи інтеграційних тестів по одному на кожен контролер
```

---

## 4. Технічна специфікація по шарах

### 4.1. Шар `Domain`

**Обов'язкові конвенції:**
1. Кожен ідентифікатор — `record`:
   ```csharp
   public record CreatureId(Guid Value)
   {
       public static CreatureId Empty() => new(Guid.Empty);
       public static CreatureId New() => new(Guid.NewGuid());
       public override string ToString() => Value.ToString();
   }
   ```
2. Усі сутності мають `private` конструктор для EF Core (імена параметрів мають відповідати властивостям) та статичний фабричний метод `New(...)`.
3. Усі властивості мають `private set` або лише `get`. Зміна стану — виключно через методи поведінки (наприклад, `UpdateDetails(...)`), які встановлюють `UpdatedAt = DateTime.UtcNow`.
4. Усі дати зберігаються та генеруються виключно в UTC (`DateTime.UtcNow`).
5. Жодних атрибутів `[Key]`, `[Required]` чи посилань на EF Core / ASP.NET у проєкті `Domain`.

**Специфікація сутностей та Value Objects:**

| Сутність / VO | Властивості та типи | Методи поведінки та фабрики |
| :--- | :--- | :--- |
| **`Creature`** | `CreatureId Id` (get)<br>`string Title` (unique)<br>`string Description`<br>`RealmId RealmId` (FK)<br>`DateTime CreatedAt` (get)<br>`DateTime? UpdatedAt`<br>`CreatureAttributes Attributes`<br>`IReadOnlyCollection<CreatureCategory> Categories`<br>`IReadOnlyCollection<CreatureImage> Images`<br>`IReadOnlyCollection<LoreRecord> LoreRecords` | `New(CreatureId id, string title, string description, RealmId realmId, CreatureAttributes? attributes)`<br>`UpdateDetails(string title, string description, RealmId realmId, CreatureAttributes? attributes)` (оновлює `UpdatedAt`) |
| **`CreatureAttributes`** *(Value Object)* | `int? DangerLevel` (1–10)<br>`int? AverageLifespanYears`<br>`decimal? WeightKg`<br>`bool? IsMagical`<br>`string? HabitatNotes` | `Empty()` — повертає екземпляр, де всі властивості мають значення `null` |
| **`Category`** | `CategoryId Id` (get)<br>`string Name` (unique)<br>`DateTime CreatedAt` (get)<br>`DateTime? UpdatedAt`<br>`IReadOnlyCollection<CreatureCategory> Creatures` | `New(CategoryId id, string name)`<br>`UpdateDetails(string name)` (оновлює `UpdatedAt`) |
| **`CreatureCategory`** *(Link Entity)* | `CreatureId CreatureId` (PK, FK)<br>`CategoryId CategoryId` (PK, FK)<br>`Creature? Creature` (навігаційна)<br>`Category? Category` (навігаційна) | `New(CreatureId creatureId, CategoryId categoryId)`<br>Складений первинний ключ `(CreatureId, CategoryId)` без окремого `Id` |
| **`CreatureImage`** | `CreatureImageId Id` (get)<br>`string OriginalName`<br>`CreatureId CreatureId` (FK) | `New(CreatureImageId id, string originalName, CreatureId creatureId)`<br>`GetStoragePath()` $\rightarrow$ повертає `$"{CreatureId}/{Id}{Path.GetExtension(OriginalName)}"` |
| **`Realm`** | `RealmId Id` (get)<br>`string Name` (unique)<br>`string Description`<br>`DateTime CreatedAt` (get)<br>`DateTime? UpdatedAt`<br>`RealmAttributes Attributes`<br>`IReadOnlyCollection<Creature> Creatures` | `New(RealmId id, string name, string description, RealmAttributes? attributes)`<br>`UpdateDetails(string name, string description, RealmAttributes? attributes)` (оновлює `UpdatedAt`) |
| **`RealmAttributes`** *(Value Object)* | `string? Climate`<br>`int? MagicDensity`<br>`bool? IsAccessibleToHumans` | `Empty()` — повертає екземпляр з `null` у всіх полях |
| **`LoreRecord`** | `LoreRecordId Id` (get)<br>`CreatureId CreatureId` (FK)<br>`string AuthorName`<br>`string Content`<br>`DateTime RecordedAt` (get) | `New(LoreRecordId id, CreatureId creatureId, string authorName, string content)` |

**Правила цілісності та видалення (`DeleteBehavior`):**
* `Creature` $\rightarrow$ `CreatureCategory`: **`Cascade`** (при видаленні істоти її зв'язки з категоріями видаляються автоматично).
* `Category` $\rightarrow$ `CreatureCategory`: **`Restrict`** (неможливо видалити категорію, якщо до неї прив'язана хоча б одна істота $\rightarrow$ помилка `409 Conflict`).
* `Creature` $\rightarrow$ `CreatureImage`: **`Cascade`** (при видаленні істоти видаляються її записи зображень у БД).
* `Creature` $\rightarrow$ `LoreRecord`: **`Cascade`** (при видаленні істоти видаляються всі записи дослідників про неї).
* `Realm` $\rightarrow$ `Creature`: **`Restrict`** (неможливо видалити світ, якщо в ньому зареєстрована хоча б одна істота $\rightarrow$ помилка `409 Conflict`).

---

### 4.2. Шар `Application`: CQRS, обробка помилок та сервіси

1. **Поділ читання та запису:**
   * Інтерфейси `I...Queries` (`ICreatureQueries`, `ICategoryQueries`, `IRealmQueries`, `ILoreRecordQueries`, `ICreatureImageQueries`) використовуються **тільки** в контролерах для `GET`-запитів. Пошук одного запису повертає `Task<Option<T>>`, списки повертають `Task<IReadOnlyList<T>>`. Окремі MediatR-запити (`Get...Query`) не створюються.
   * Інтерфейси `I...Repository` використовуються **тільки** в обробниках команд MediatR.
2. **Команди та конвеєр валідації:**
   * Кожна операція запису оформлюється як окремий `record Command : IRequest<Either<TError, TResult>>` та `CommandHandler` в одному файлі (наприклад, `CreateCreatureCommand.cs`).
   * Кожна команда має валідатор `AbstractValidator<TCommand>`, який автоматично виконується через `ValidationBehaviour<TRequest, TResponse>` до виклику обробника.
   * Усі обробники будуються на комбінаторах `LanguageExt` (`Match`, `MatchAsync`, `BindAsync`) без перевірок на `null` та без викидання бізнес-винятків.
3. **Транзакційність оновлення істоти (`UpdateCreatureCommand`):**
   * Оновлення полів `Creature`, перевірка існування `RealmId` та всіх нових `CategoryId`, а також ресинхронізація таблиці `creature_categories` (додавання нових пар та видалення відв'язаних) виконуються **в одній транзакції БД**. Якщо повертається `Left` або стається виняток — транзакція відкочується (`Rollback`), на `Right` — фіксується (`Commit`).
4. **Зовнішні сервіси (інтерфейси в `Application`, реалізації в `Infrastructure`):**
   * `INotificationService`: метод `Task SendCreatureCreatedNotificationAsync(Creature creature, CancellationToken cancellationToken)` викликається в `CreateCreatureCommandHandler` одразу після успішного збереження істоти в БД.
   * `IFileStorageService`: методи `Task UploadAsync(string path, Stream content, CancellationToken cancellationToken)` та `Task DeleteAsync(string path, CancellationToken cancellationToken)`. Файли зберігаються локально у директорію, вказану в `StorageSettings` (наприклад, `Storage/{creatureId}/{imageId}{extension}`).
5. **Ієрархії помилок (успадковані від `Exception`, але повертаються як значення `Left`):**
   * `CreatureException`: `CreatureAlreadyExistsException`, `CreatureNotFoundException`, `CreatureCategoriesNotFoundException(IReadOnlyList<CategoryId> MissingIds)`, `CreatureRealmNotFoundException(RealmId RealmId)`, `CreatureUnhandledException`.
   * `CategoryException`: `CategoryAlreadyExistsException`, `CategoryNotFoundException`, `CategoryHasCreaturesException`, `CategoryUnhandledException`.
   * `RealmException`: `RealmAlreadyExistsException`, `RealmNotFoundException`, `RealmHasCreaturesException`, `RealmUnhandledException`.
   * `LoreRecordException`: `LoreRecordNotFoundException`, `LoreRecordCreatureNotFoundException`, `LoreRecordUnhandledException`.
   * `CreatureImageException`: `CreatureImageNotFoundException`, `CreatureImageCreatureNotFoundException`, `CreatureImageUnhandledException`.

---

### 4.3. Шар `Infrastructure`: база даних PostgreSQL

* Для кожної сутності створюється окремий клас `IEntityTypeConfiguration<T>`, який підключається автоматично через `modelBuilder.ApplyConfigurationsFromAssembly(...)`.
* Використовується `.UseSnakeCaseNamingConvention()` для автоматичного іменування всіх таблиць і колонок у форматі `snake_case`.
* Усі типізовані ідентифікатори мають `ValueConverter` у `Guid`, а всі `DateTime` — `DateTimeUtcConverter`.
* Властивості `Creature.Attributes` та `Realm.Attributes` налаштовуються через `builder.OwnsOne(x => x.Attributes, b => b.ToJson())` у колонку типу `jsonb` (обов'язково з викликом `dataSourceBuilder.EnableDynamicJson()`).
* На унікальних полях (`Creature.Title`, `Category.Name`, `Realm.Name`) створюються унікальні індекси `builder.HasIndex(...).IsUnique()`.
* Налаштування додатку (наприклад, шлях збереження файлів) прив'язуються до строго типізованого класу конфігурації (`StorageSettings`).
* Міграції EF Core комітяться в репозиторій і автоматично застосовуються при запуску застосунку через `ApplicationDbContextInitialiser`.

---

### 4.4. Шар `Api`: ендпоінти, DTO та валідація

**Правила шару `Api`:**
* Контролери отримують лише `ISender` та потрібні `I...Queries`. У контролерах заборонені `try/catch` та перевірки `if (x is null)` / `if (id == Guid.Empty)`.
* Вхідні та вихідні моделі — `record` DTO (наприклад, `CreatureDto`, `CreateCreatureDto`, `UpdateCreatureDto`) з методом `FromDomainModel(...)`. Доменні сутності ніколи не повертаються напряму.
* Помилки перетворюються на HTTP-відповіді через extension-методи (`ToObjectResult()`):
   * `...AlreadyExistsException`, `...HasCreaturesException` $\rightarrow$ **`409 Conflict`**
   * `...NotFoundException`, `...CategoriesNotFoundException`, `...RealmNotFoundException` $\rightarrow$ **`404 Not Found`**
   * `...UnhandledException` $\rightarrow$ **`500 Internal Server Error`**
   * Помилки валідації (`ValidationException` через `ValidationExceptionFilter`) $\rightarrow$ **`400 Bad Request`** з тілом `ValidationProblemDetails`.

**Повний перелік ендпоінтів (21 маршрут):**

| Контролер | Метод та маршрут | Опис операції | Статус-коди |
| :--- | :--- | :--- | :--- |
| **`CategoriesController`** | `GET /categories` | Отримати список усіх категорій | `200` |
| | `GET /categories/{id:guid}` | Отримати категорію за ID | `200`, `404` |
| | `POST /categories` | Створити нову категорію (`CreateCategoryDto`) | `201`, `400`, `409` |
| | `PUT /categories` | Оновити назву категорії (`UpdateCategoryDto` з `Id` у тілі) | `200`, `400`, `404`, `409` |
| | `DELETE /categories/{id:guid}` | Видалити категорію (якщо немає прив'язаних істот) | `204`, `404`, `409` |
| **`RealmsController`** | `GET /realms` | Отримати список усіх світів | `200` |
| | `GET /realms/{id:guid}` | Отримати світ за ID разом з `Attributes` | `200`, `404` |
| | `POST /realms` | Створити новий світ (`CreateRealmDto`) | `201`, `400`, `409` |
| | `PUT /realms` | Оновити світ (`UpdateRealmDto` з `Id` у тілі) | `200`, `400`, `404`, `409` |
| | `DELETE /realms/{id:guid}` | Видалити світ (якщо у ньому немає істот) | `204`, `404`, `409` |
| **`CreaturesController`** | `GET /creatures` | Список істот із призначеними категоріями та світом. Підтримує query-фільтри: `?search=&categoryId=&realmId=&isMagical=` | `200` |
| | `GET /creatures/{id:guid}` | Отримати детальну інформацію про істоту за ID | `200`, `404` |
| | `POST /creatures` | Створити істоту (`CreateCreatureDto`), прив'язати категорії та світ, надіслати сповіщення через `INotificationService` | `201`, `400`, `404` *(неіснуючі ID груп або світу)*, `409` |
| | `PUT /creatures` | Оновити істоту (`UpdateCreatureDto` з `Id` у тілі) та ресинхронізувати категорії в одній транзакції | `200`, `400`, `404`, `409` |
| | `DELETE /creatures/{id:guid}` | Видалити істоту (каскадно видаляє зв'язки, зображення та записи дослідників) | `204`, `404` |
| **`CreatureImagesController`** | `GET /creatures/{creatureId:guid}/images` | Отримати список зображень істоти | `200`, `404` |
| | `POST /creatures/{creatureId:guid}/images` | Завантажити файл (`multipart/form-data`, `IFormFile`), створити запис у БД та зберегти у сховищі за шляхом `{creatureId}/{imageId}{extension}` | `201`, `400`, `404` |
| | `DELETE /creatures/{creatureId:guid}/images/{imageId:guid}` | Видалити запис зображення з БД та файл зі сховища | `204`, `404` |
| **`LoreRecordsController`** | `GET /creatures/{creatureId:guid}/records` | Отримати всі записи дослідників для істоти | `200`, `404` |
| | `POST /creatures/{creatureId:guid}/records` | Додати новий запис дослідника (`CreateLoreRecordDto`) | `201`, `400`, `404` |
| | `DELETE /creatures/{creatureId:guid}/records/{recordId:guid}` | Видалити запис дослідника | `204`, `404` |

**Правила валідації (FluentValidation):**

| Сутність | Поле | Правила перевірки |
| :--- | :--- | :--- |
| **Будь-яка команда** | `Id` / `CreatureId` / `RealmId` | Не порожній (`NotEmpty()`, тобто `Guid.Empty` заборонено) |
| **`Category`** | `Name` | Обов'язкове (`NotEmpty`), 2–255 символів, унікальне в БД |
| **`Realm`** | `Name` | Обов'язкове (`NotEmpty`), 3–255 символів, унікальне в БД |
| | `Description` | Обов'язкове (`NotEmpty`), 3–500 символів |
| | `Attributes.MagicDensity` | Якщо задано — від `0` до `100` |
| **`Creature`** | `Title` | Обов'язкове (`NotEmpty`), 3–255 символів, унікальне в БД |
| | `Description` | Обов'язкове (`NotEmpty`), 3–500 символів |
| | `CategoryIds` | Обов'язкове (`NotEmpty`), список не порожній, кожен елемент `!= Guid.Empty` |
| | `Attributes.DangerLevel` | Якщо задано — від `1` до `10` |
| | `Attributes.AverageLifespanYears` | Якщо задано — більше `0` |
| | `Attributes.WeightKg` | Якщо задано — більше `0` |
| **`CreatureImage`** | `File` | Не порожній (`Length > 0`), дозволені розширення (`.jpg`, `.jpeg`, `.png`, `.webp`), розмір до `5 MB` |
| **`LoreRecord`** | `AuthorName` | Обов'язкове (`NotEmpty`), 2–100 символів |
| | `Content` | Обов'язкове (`NotEmpty`), 5–1000 символів |

---

### 4.5. Єдиний стандарт стилістики та еталонні шаблони (з лабораторних і КР)

Усі модулі проєкту повинні суворо дотримуватися стилю, прийнятого на лабораторних і контрольних роботах курсу:

1. **Команди MediatR (тільки для запису — `POST`, `PUT`, `DELETE`):**
   * Описуються як `public sealed record ...Command : IRequest<Either<TError, TResult>>` із властивостями `{ get; init; }` та примітивними типами вхідних даних (`Guid`, `string`, `int`, `bool`, `IReadOnlyList<Guid>`), а не positional records із доменними ID.
   * Конвертація примітивних `Guid` у типізовані доменні ID (`new CategoryId(request.Id)`) виконується всередині методу `Handle`.
   * Усі обробники команд будуються виключно на комбінаторах `Match`, `MatchAsync`, `BindAsync` та `Left<...>()` / `Right<...>()` (без `.IsSome`, `.IsNone`, `.Value`, `.IfNone(() => throw ...)`), а також прокидають `OperationCanceledException`:

   ```csharp
   // Еталон команди, валідатора та обробника (шаблон КР):
   public sealed record UpdateCategoryCommand : IRequest<Either<CategoryException, Category>>
   {
       public required Guid Id { get; init; }
       public required string Name { get; init; }
   }

   public sealed class UpdateCategoryCommandValidator : AbstractValidator<UpdateCategoryCommand>
   {
       public UpdateCategoryCommandValidator()
       {
           RuleFor(x => x.Id).NotEmpty();
           RuleFor(x => x.Name).NotEmpty().MinimumLength(2).MaximumLength(255);
       }
   }

   public sealed class UpdateCategoryCommandHandler(
       ICategoryRepository categoryRepository,
       IWriteFailureHandler writeFailureHandler)
       : IRequestHandler<UpdateCategoryCommand, Either<CategoryException, Category>>
   {
       public async Task<Either<CategoryException, Category>> Handle(
           UpdateCategoryCommand request,
           CancellationToken cancellationToken)
       {
           var categoryId = new CategoryId(request.Id);

           try
           {
               var existingCategory = await categoryRepository.GetByIdAsync(categoryId, cancellationToken);

               return await existingCategory.MatchAsync(
                   Some: category => CheckDuplicateAndUpdateAsync(category, request.Name, cancellationToken),
                   None: () => Left<CategoryException, Category>(new CategoryNotFoundException(categoryId)));
           }
           catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
           {
               throw;
           }
           catch (Exception exception)
           {
               return Left<CategoryException, Category>(
                   writeFailureHandler.ForCategory(exception, categoryId, request.Name));
           }
       }
   }
   ```

2. **Контракти `I...Queries` (читання без MediatR):**
   * Пошук одного запису за ID повертає `Task<Option<T>>`.
   * Отримання списків (включно з вкладеними колекціями, як-от зображення чи записи істоти) повертає `Task<IReadOnlyList<T>>` без обгортання списку в `Option`.

   ```csharp
   // Еталон інтерфейсу читання:
   public interface ICategoryQueries
   {
       Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken cancellationToken);
       Task<Option<Category>> GetByIdAsync(CategoryId id, CancellationToken cancellationToken);
   }
   ```

3. **Контролери (`GET` напряму через `I...Queries`, запис через `ISender`):**
   * Окремі MediatR-запити (`GetCategoryByIdQuery` тощо) не створюються.
   * У контролерах заборонені перевірки `if (id == Guid.Empty)`, `if (x is null)` та блоки `try/catch`.

   ```csharp
   // Еталон дій контролера (шаблон КР):
   [HttpGet("{id:guid}")]
   public async Task<ActionResult<CategoryDto>> GetById(
       Guid id,
       CancellationToken cancellationToken)
   {
       var entity = await categoryQueries.GetByIdAsync(new CategoryId(id), cancellationToken);

       return entity.Match<ActionResult<CategoryDto>>(
           category => CategoryDto.FromDomainModel(category),
           () => NotFound());
   }

   [HttpPut]
   public async Task<ActionResult<CategoryDto>> Update(
       [FromBody] UpdateCategoryDto request,
       CancellationToken cancellationToken)
   {
       var command = new UpdateCategoryCommand
       {
           Id = request.Id,
           Name = request.Name
       };

       var result = await sender.Send(command, cancellationToken);

       return result.Match<ActionResult<CategoryDto>>(
           category => CategoryDto.FromDomainModel(category),
           error => error.ToObjectResult());
   }
   ```

4. **Фабрики помилок (`*ErrorFactory`):**
   * Повертають `new ObjectResult(error.Message) { StatusCode = ... }` (`409 Conflict`, `404 Not Found`, `500 Internal Server Error`) без `ProblemDetails` (він використовується тільки для `400 Bad Request` у `ValidationExceptionFilter`).

   ```csharp
   // Еталон фабрики помилок (шаблон КР):
   public static class CategoryErrorFactory
   {
       public static ObjectResult ToObjectResult(this CategoryException error)
       {
           return new ObjectResult(error.Message)
           {
               StatusCode = error switch
               {
                   CategoryAlreadyExistsException or CategoryHasCreaturesException => StatusCodes.Status409Conflict,
                   CategoryNotFoundException => StatusCodes.Status404NotFound,
                   CategoryUnhandledException => StatusCodes.Status500InternalServerError,
                   _ => throw new NotImplementedException("Category error handler is not implemented.")
               }
           };
       }
   }
   ```

---

### 4.6. Шар `Tests`: вимоги до інтеграційного тестування

1. `IntegrationTestWebFactory<Program>` запускає PostgreSQL у Docker через `Testcontainers.PostgreSql` та підміняє `INotificationService` на in-memory заглушку (`TestNotificationService`), яка зберігає надіслані сповіщення у список для перевірки в тестах.
2. Усі тестові класи успадковують `BaseIntegrationTest` та реалізують `IAsyncLifetime`: створюють початкові дані в `InitializeAsync` через фабрики з `Tests.Data`, викликають `Context.ChangeTracker.Clear()`, а в `DisposeAsync` повністю очищають таблиці в правильному порядку (з урахуванням `Restrict` зовнішніх ключів: спочатку `LoreRecords`, `CreatureImages`, `CreatureCategories`, `Creatures`, потім `Categories` та `Realms`).
3. Кожен тест перевіряє не лише HTTP статус-код і тіло відповіді, а й реальний стан таблиць у БД через `ApplicationDbContext`.
4. Усі 17 мінімальних сценаріїв із вимог фінального проєкту + сценарії для `Realms`, `LoreRecords` та `Restrict`-видалення повинні успішно проходити командою `dotnet test` на чистій машині без локально запущеного PostgreSQL.

---

## 5. Регламент командної роботи, GitHub та бази даних

### 5.1. Стратегія роботи з GitHub (спрощена схема на 3 гілки)

У репозиторії використовуються лише **три постійні гілки**:
1. **`main`** — головна стабільна гілка проєкту (здається викладачу). Прямі пуші в `main` (`git push origin main`) заборонені.
2. **`daria`** — особиста робоча гілка **Дар'ї**.
3. **`nazar`** — особиста робоча гілка **Назара**.

**Цикл виконання будь-якої задачі (4 кроки):**
1. **Синхронізація перед стартом:** підтягнути актуальний стан `main` у свою робочу гілку:
   ```bash
   git checkout daria   # або nazar
   git pull origin main
   ```
2. **Розробка та коміти:** писати код у своїй гілці та регулярно фіксувати прогрес невеликими комітами (`git push origin daria` / `git push origin nazar`).
3. **Відкриття Pull Request (PR):** після завершення задачі створити на GitHub Pull Request зі своєї гілки (`daria` або `nazar`) у гілку `main`.
4. **Перевірка та злиття (Merge):** партнер перевіряє PR і натискає **Merge pull request** (обираючи **Create a merge commit**, а не *Squash and merge*, щоб зберігалася інкрементальна історія комітів).

### 5.2. Правила оформлення комітів та безпека

* **Інкрементальна історія:** один суцільний коміт з усім проєктом не приймається. Коміт робиться після кожного завершеного логічного кроку.
* **Формат повідомлення коміту:** `<тип>: <короткий опис англійською мовою>`

| Префікс | Коли використовувати | Приклад коміту |
| :--- | :--- | :--- |
| **`feat:`** | Додавання нової сутності, команди, ендпоінта або сервісу | `feat: add Realm entity and attributes value object` |
| **`test:`** | Написання або оновлення інтеграційних тестів | `test: add integration tests for CategoriesController` |
| **`fix:`** | Виправлення помилок у коді чи конфігурації | `fix: return 409 when deleting category with creatures` |
| **`chore:`** | Налаштування проєкту, NuGet-пакети, Docker, міграції | `chore: add Initial EF Core migration` |
| **`docs:`** | Написання або оновлення документації (`README.md`) | `docs: add domain mapping and setup guide to README` |

* **Заборона на секрети:** у репозиторій заборонено комітити реальні паролі, токени або ключі доступу; дозволені лише локальні значення за замовчуванням (`User Id=postgres; Password=postgres`).

### 5.3. Робота з PostgreSQL, Docker та міграціями EF Core

1. **Локальна база даних для розробки:**
   * Кожен учасник запускає PostgreSQL у власному локальному Docker-контейнері за допомогою спільного файлу `docker-compose.yml` у корені проєкту (`docker compose up -d`).
   * Фізичні дані у кожного локальні, а структура таблиць синхронізується через міграції EF Core у Git.
   * Оскільки під час старту API автоматично викликається `ApplicationDbContextInitialiser` (`MigrateAsync()`), після отримання змін із `main` (`git pull origin main`) локальна база оновлюється сама при наступному запуску застосунку.
2. **Правило генерації міграцій (захист від конфліктів):**
   * Не можна генерувати міграції одночасно у двох гілках, щоб не пошкодити `ApplicationDbContextModelSnapshot.cs`.
   * Перед запуском команди `dotnet ef migrations add ...` потрібно написати в чат партнеру, підтягнути свіжий `main` і переконатися, що рішення збирається без помилок.
   * Якщо конфлікт у файлі міграції все ж виник — видалити свою ще не злиту міграцію (`dotnet ef migrations remove --project src/Infrastructure --startup-project src/Api`), зробити `git pull origin main` і згенерувати міграцію заново.
3. **База даних для тестів:**
   * Інтеграційні тести не використовують локальний контейнер розробника. Під час запуску `dotnet test` фабрика `IntegrationTestWebFactory` автоматично піднімає окремий чистий контейнер PostgreSQL через `Testcontainers.PostgreSql`, застосовує міграції і видаляє контейнер після завершення тестів.

---

## 6. Протокол комунікації та взаємної перевірки (Code Review)

### Правило №1. Попередження перед зміною спільних файлів
Перед редагуванням спільних файлів каркасу (`ApplicationDbContext.cs`, `Program.cs`, `SetupModule.cs`, `Tests.Common/*`) потрібно написати коротке повідомлення в чат, щоб не змінювати їх одночасно.

### Правило №2. Шаблон звіту після виконання задачі
Коли задача закомічена у свою гілку та створено Pull Request у `main`, автор надсилає в спільний чат повідомлення за таким шаблоном:

```text
✅ Готовий PR: <назва задачі>
🔗 Посилання: <посилання на PR у GitHub>
📌 Що зроблено:
- ...
- ...
🗄️ Нова міграція БД: Так (<назва міграції>) / Ні
👀 На що звернути увагу при перевірці: <коротко, якщо є нюанси>
```

### Правило №3. Чеклист перевірки партнера перед натисканням Merge
Перед тим як прийняти PR партнера в `main`, рев'юер виконує три перевірки:
1. **Локальний запуск:** підтягнути гілку партнера (`git fetch origin` $\rightarrow$ `git checkout daria` або `nazar`), виконати `dotnet build` та `dotnet test` у JetBrains Rider або терміналі — усі проєкти мають збиратися, а тести проходити без помилок.
2. **Контроль архітектурних правил:**
   * у контролерах немає `try/catch`, `if (x is null)` та `if (id == Guid.Empty)`;
   * команди повертають `Either<TError, TResult>`, а одиночні запити `Queries` — `Option<T>`;
   * обмеження довжини полів у FluentValidation збігаються з налаштуваннями колонок у `IEntityTypeConfiguration<T>`.
3. **Правило взаємного захисту:** якщо будь-який метод або клас партнера незрозумілий, рев'юер ставить запитання в коментарі до PR або в чаті, щоб на захисті обидва учасники могли впевнено пояснити роботу всього проєкту.

---

## 7. Поетапний план та розподіл задач між учасниками

| Етап | Задачі Дар'ї (гілка `daria`) | Задачі Назара (гілка `nazar`) | Синхронізація в `main` |
| :--- | :--- | :--- | :--- |
| **Етап 0. Каркас рішення** | Створює репозиторій `FantasticBombastic` на GitHub, `docker-compose.yml`, усі 7 проєктів, встановлює NuGet-пакети, налаштовує `ValidationBehaviour`, `ValidationExceptionFilter`, `DateTimeUtcConverter`, `SetupModule`, `DbModule` та `Tests.Common` (`IntegrationTestWebFactory`, `BaseIntegrationTest`). | Клонує репозиторій, переходить у гілку `nazar`, запускає `docker compose up -d` та перевіряє збірку (`dotnet build`). | Дар'я зливає каркас у `main`, Назар робить `git pull origin main`. |
| **Етап 1. Домен і конфігурації БД** | Реалізує сутності та типізовані ID: `Creature`, `CreatureAttributes`, `CreatureCategory`, `CreatureImage` + їхні класи `IEntityTypeConfiguration<T>` (налаштування `jsonb` та `Cascade`). | Реалізує сутності та типізовані ID: `Category`, `Realm`, `RealmAttributes`, `LoreRecord` + їхні класи `IEntityTypeConfiguration<T>` (налаштування `jsonb` та `Restrict`/`Cascade`). | Обидва зливають код у `main`. Після цього Дар'я додає всі `DbSet<>` у `ApplicationDbContext` і створює спільну міграцію `Initial`. |
| **Етап 2. Логіка (`Application`) та `Api`** | Реалізує репозиторії, `Queries`, команди, валідатори, фабрики помилок, DTO та контролери для `Creatures` (включно з транзакційним `PUT` та фільтрацією в `GET`) і `CreatureImages`, а також `INotificationService` і `IFileStorageService` (збереження файлів на диск). | Реалізує репозиторії, `Queries`, команди, валідатори, фабрики помилок, DTO та контролери для `Categories` (з перевіркою `409` при видаленні), `Realms` (з перевіркою `409` при видаленні) та `LoreRecords`. | Почергові PR у `main` після кожного завершеного контролера (наприклад, спочатку `Categories`, потім `Realms`, потім `Creatures`). |
| **Етап 3. Інтеграційні тести** | Додає `TestNotificationService` у `Tests.Common`, фабрики даних `CreaturesTestData` і `CreatureImagesTestData` у `Tests.Data`, пише тести для `CreaturesController` та `CreatureImagesController`. | Додає фабрики даних `CategoriesTestData`, `RealmsTestData` і `LoreRecordsTestData` у `Tests.Data`, пише тести для `CategoriesController`, `RealmsController` та `LoreRecordsController`. | Почергові PR у `main` після покриття тестами кожного контролера. |
| **Етап 4. Фіналізація та захист** | Перевіряє проходження всіх тестів (`dotnet test`) на чистій БД, пише розділи `README.md` (мапінг сутностей і запуск тестів). | Проганяє всі 21 ендпоінт через Swagger / `.http` у Rider, пише розділ `README.md` із запуском API та описом ендпоінтів. | Фінальний PR у `main` та спільна підготовка до відповідей на захисті. |
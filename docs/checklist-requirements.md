# Соответствие требованиям

## Функциональные требования

| № задания | Требование | Файлы / классы | Статус и проверка |
| --- | --- | --- | --- |
| 1 | Самовыдвиженец и партийный кандидат | [SelfNominee.cs](../src/MayorElection.Domain/Entities/SelfNominee.cs), [PartyCandidate.cs](../src/MayorElection.Domain/Entities/PartyCandidate.cs), [CandidateMapping.cs](../src/MayorElection.Services/CandidateMapping.cs), [CandidateEditForm.cs](../src/MayorElection.WinForms/CandidateEditForm.cs) | Реализовано; round-trip типов и GUI-добавление обоих шаблонов. |
| 2 | Обязательные поля, ФИО, даты, партия | [Participant.cs](../src/MayorElection.Domain/Entities/Participant.cs), [CandidateDto.cs](../src/MayorElection.Services/DTOs/CandidateDto.cs), [DtoValidation.cs](../src/MayorElection.Services/Validation/DtoValidation.cs), [CandidateValidator.cs](../src/MayorElection.Services/Validation/CandidateValidator.cs), CandidateEditForm / RoundedDatePicker | Реализовано; UnitTests и ServiceTests. Юридическая достоверность названия партии не проверяется по внешнему реестру. |
| 3 | Иерархия Participant → Candidate → SelfNominee/PartyCandidate; ElectionCommissionMember | [Domain/Entities](../src/MayorElection.Domain/Entities), [ParticipantConfiguration.cs](../src/MayorElection.Data/Configurations/ParticipantConfiguration.cs) | Реализовано; TPH, DataIntegrationTests. |
| 4 | Номер, регистрация, статус | [Candidate.cs](../src/MayorElection.Domain/Entities/Candidate.cs), [CandidateStatus.cs](../src/MayorElection.Domain/Enums/CandidateStatus.cs), [CandidateConfiguration.cs](../src/MayorElection.Data/Configurations/CandidateConfiguration.cs) | Реализовано; unique/CHECK/FK в SQLite, тесты статусов и порядка. |
| 5 | DataGridView, фильтры по статусу и шаблону | [MainForm.cs](../src/MayorElection.WinForms/MainForm.cs), [CandidateService.cs](../src/MayorElection.Services/CandidateService.cs), [CandidateRepository.cs](../src/MayorElection.Data/Repositories/CandidateRepository.cs) | Реализовано; оба фильтра применяются совместно, список сортируется по Position. |
| 6 | CRUD и смена статуса/регистрационных данных | CandidateService: AddAsync/GetAsync/UpdateAsync/DeleteAsync/ChangeStatusAsync; CandidateEditForm; MainForm | Реализовано; тесты CRUD-сценариев. Id, Position и шаблон не меняются обычным редактированием. |
| 7 | Выбор статуса и фильтров через контролы | MainForm: statusFilter/templateFilter/newStatus; CandidateEditForm: status/template | Реализовано; ComboBox, визуальная проверка форм. |
| 8 | Сохранение/загрузка списка из файла | [ExportService.cs](../src/MayorElection.Services/ExportService.cs), MainForm / JsonFileDialog | Реализован разрешённый вариант JSON; XML не требуется. Импорт атомарно заменяет полный список. |
| 9 | Изменение состава и порядка | [ListOrderService.cs](../src/MayorElection.Services/ListOrderService.cs), CandidateService.AddAsync/DeleteAsync, MainForm | Реализовано; движение в полном списке, непрерывные номера после удаления; UnitTests/ServiceTests. |
| 10 | Регистрация, PasswordHasher и TOTP | [AuthService.cs](../src/MayorElection.Services/AuthService.cs), [Data/DependencyInjection.cs](../src/MayorElection.Data/DependencyInjection.cs), [ApplicationUser.cs](../src/MayorElection.Domain/Entities/ApplicationUser.cs), [TwoFactorSetupForm.cs](../src/MayorElection.WinForms/TwoFactorSetupForm.cs) | Реализовано; Identity, 210 000 итераций, стандартный authenticator provider; тесты хеша/2FA. |

## Строгие требования безопасности

| Требование | Реализация | Подтверждение / граница |
| --- | --- | --- |
| Логин, пароль, подтверждение | [AuthDtos.cs](../src/MayorElection.Services/DTOs/AuthDtos.cs) / RegisterRequest, AuthService.RegisterAsync, [RegisterForm.cs](../src/MayorElection.WinForms/RegisterForm.cs) | Required/StringLength/Compare, правила Identity, тест регистрации. |
| Только стандартный PasswordHasher, минимум 100 000 итераций | Data/DependencyInjection: Configure&lt;PasswordHasherOptions&gt;(IterationCount = 210_000); UserManager.CreateAsync/CheckPasswordAsync | Стандартный PBKDF2 Identity; своего password-hasher нет; UnitTests и bootstrap-тест. |
| TOTP через Identity, QR для аутентификатора | AuthService.Begin2FASetupAsync/Enable2FAAsync/Verify2FAAsync, AddDefaultTokenProviders, TwoFactorSetupForm / QRCoder | Генерация ключа и проверка кода через UserManager; QR строится локально. Внешний аутентификатор вручную полностью не проверялся. |
| Блокировка 5 ошибок / 15 минут | Data/DependencyInjection / IdentityOptions.Lockout; AuthService.FailedAsync | AccessFailedAsync/IsLockedOutAsync; неверный TOTP учитывается, верный пароль отдельно не сбрасывает ошибки; тесты. |
| Сессия в DI scope | [UserSession.cs](../src/MayorElection.Services/UserSession.cs), [Services/DependencyInjection.cs](../src/MayorElection.Services/DependencyInjection.cs), [ElectionApplicationContext.cs](../src/MayorElection.WinForms/ElectionApplicationContext.cs) | Создаётся после всех факторов, при выходе scope уничтожается; Logout-тест. |
| Пользователи в той же БД | [AppDbContext.cs](../src/MayorElection.Data/AppDbContext.cs) : IdentityDbContext&lt;ApplicationUser&gt; | Identity EF stores и кандидаты используют один scoped DbContext. |
| Нет хардкода admin-пароля | [DatabaseInitializer.cs](../src/MayorElection.Data/DatabaseInitializer.cs), [BootstrapConsole.cs](../src/MayorElection.WinForms/BootstrapConsole.cs) | RandomNumberGenerator, создание через UserManager, однократный вывод в консоль; bootstrap-тест. Константы паролей только в Tests. |

## Архитектура, платформа и структура solution

| Требование | Где реализовано | Статус / уточнение |
| --- | --- | --- |
| MayorElection.sln и пять проектов | [solution](../MayorElection.sln), `.csproj` в src/ и tests/ | Domain/Data/Services — net8.0, UI — net8.0-windows, Tests — net8.0. |
| Windows Forms и DI всех форм | [Program.cs](../src/MayorElection.WinForms/Program.cs); LoginForm, RegisterForm, TwoFactorSetupForm, MainForm, CandidateEditForm | Формы и фабрики зарегистрированы в DI; Application.Run получает ElectionApplicationContext из контейнера. |
| SOLID, разделение обязанностей | [архитектура](architecture.md), [Domain/Repositories](../src/MayorElection.Domain/Repositories), Services, Data | Services не зависит от EF/UI; Domain имеет требуемую зависимость от IdentityUser. Формы выполняют представление и вызовы сервисов. |
| Repository и Unit of Work | ICandidateRepository, IUnitOfWork; [CandidateRepository.cs](../src/MayorElection.Data/Repositories/CandidateRepository.cs), [UnitOfWork.cs](../src/MayorElection.Data/Repositories/UnitOfWork.cs) | Scoped DbContext; сохранение и транзакции в UoW, rollback проверяется. |
| Service Layer, DTO, маппинг | AuthService/CandidateService/ListOrderService/ExportService, [DTOs](../src/MayorElection.Services/DTOs), CandidateMapping | Ручной маппинг обоснован в README; бизнес-правила не помещены в формы. |
| DataAnnotations + FluentValidation | Domain-сущности, DTO, DtoValidation, CandidateValidator, [ServiceForm.cs](../src/MayorElection.WinForms/Ui/ServiceForm.cs) | Правила — Services; UI отображает ошибки через ErrorProvider. |
| SQLite и Fluent API EF Core | AppDbContext, [Configurations](../src/MayorElection.Data/Configurations), Data `.csproj` | Внешний сервер не требуется; TPH и ограничения БД. |
| Миграция, созданная dotnet ef | [InitialCreate.cs](../src/MayorElection.Data/Migrations/20261115155519_InitialCreate.cs), Designer и ModelSnapshot | Миграция включена в проект Data. |
| Seed статусов | [CandidateStatusConfiguration.cs](../src/MayorElection.Data/Configurations/CandidateStatusConfiguration.cs) / HasData | 3 статуса; проверено DataIntegrationTests. |
| Строка подключения в конфигурации | [appsettings.json](../src/MayorElection.WinForms/appsettings.json), Data/DependencyInjection, AppDbContextFactory | Не зашита в сервисы; тесты используют отдельные конфигурации SQLite в памяти. |
| ILogger и файл Serilog | Program / UseSerilog / WriteTo.File; логгеры сервисов и ServiceForm | `%LOCALAPPDATA%/MayorElection/logs`, ежедневный rolling; секреты не передаются в сообщения приложения. |
| Минимум 5 тестов | [UnitTests.cs](../tests/MayorElection.Tests/UnitTests.cs), [ServiceTests.cs](../tests/MayorElection.Tests/ServiceTests.cs), [DataIntegrationTests.cs](../tests/MayorElection.Tests/DataIntegrationTests.cs) | 6 модульных + 16 интеграционных; все 22 прошли при проверке. |
| README, .gitignore, правила Codex | [README](../README.md), [.gitignore](../.gitignore), [AGENTS.md](../AGENTS.md) | Инструкции запуска, архитектура и правила разработки. |


## Запуск в IDE

MayorElection.sln открывается в Visual Studio; MayorElection.slnLaunch задаёт запускаемый проект MayorElection.WinForms. Приложение запускается кнопкой «Запуск» или F5.

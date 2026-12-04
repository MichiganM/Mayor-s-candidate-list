# Отчёт о тестировании

## Результат

Набор: **22 теста, 22 Passed, 0 Failed, 0 пропущенных**.
Конфигурация: Release, Windows x64, целевая платформа net8.0.
Используются 6 модульных и 16 интеграционных тестов. Интеграционные тесты
работают с изолированной SQLite в памяти и временными JSON-файлами.

## Модульные тесты — 6

Источник: [UnitTests.cs](../tests/MayorElection.Tests/UnitTests.cs).
Полное имя имеет префикс `MayorElection.Tests.UnitTests.`. SQLite, файловая система
и WinForms не используются; для сервисов подставлены тестовые doubles.

| Имя теста | Что проверяет | Статус |
| --- | --- | --- |
| `Invalid_party_candidate_is_rejected_before_repository_write` | Пустая партия вызывает ValidationException до изменения репозитория и сохранения. | Passed |
| `Status_change_preserves_registration_and_identity` | Изменяется статус, остальные данные DTO, идентификатор и позиция сохраняются. | Passed |
| `Moving_down_changes_order_without_changing_candidate_composition` | Перемещение вниз меняет позиции и порядок двух записей, сохраняя состав и данные кандидатов. | Passed |
| `Identity_hash_is_salted_and_never_equals_plaintext` | Два хеша одного пароля различаются, не совпадают с паролем; Identity принимает верный пароль и отклоняет неверный. | Passed |
| `Identity_authenticator_accepts_current_code_and_rejects_invalid_six_digit_code` | Настоящий AuthenticatorTokenProvider принимает текущий TOTP и отклоняет шестизначный код вне допустимого окна. | Passed |
| `Validator_uses_injected_date_and_accepts_hyphenated_names_without_patronymic` | Разрешены двойная фамилия и отсутствие отчества; будущая дата регистрации отклоняется относительно внедрённых часов. | Passed |

## Интеграционные тесты сервисов — 13

Источник: [ServiceTests.cs](../tests/MayorElection.Tests/ServiceTests.cs).
Префикс: `MayorElection.Tests.ServiceTests.`. Используются настоящие SQLite в памяти,
EF Core и Identity; JSON-сценарии работают с временными файлами.

| Имя теста | Что проверяет | Статус |
| --- | --- | --- |
| `Candidate_validation_rejects_bad_name_dates_and_missing_party_before_save` | Цифры в имени, регистрация до рождения и отсутствие партии отклоняются; список остаётся пустым. | Passed |
| `Status_change_and_edit_preserve_id_and_position` | Смена статуса, редактирование фамилии, фильтрация по статусу; переданная позиция не меняет номер, неизвестный enum отклоняется. | Passed |
| `Move_and_delete_keep_contiguous_unique_positions` | Перемещение внутри списка и на границах, удаление и добавление сохраняют уникальные непрерывные номера. | Passed |
| `Json_round_trip_restores_templates_order_and_status` | Экспорт/импорт восстанавливает DTO, шаблоны, порядок и статусы; повторный импорт тех же Id работает в том же scope. | Passed |
| `Invalid_json_import_leaves_existing_list_intact` | Неправильные позиции и синтаксически испорченный JSON не изменяют текущий список. | Passed |
| `Import_database_failure_rolls_back_deletion_and_scope_remains_usable` | Конфликт Id кандидата с участником комиссии откатывает замену списка; после ошибки в scope можно добавить запись. | Passed |
| `Editing_template_is_rejected_without_changing_candidate` | Замена шаблона существующей записи отклоняется, прежний DTO сохраняется. | Passed |
| `Registration_checks_confirmation_and_stores_only_identity_hash` | Несовпадающее подтверждение не создаёт пользователя; корректная регистрация сохраняет проверяемый Identity-хеш, ToString DTO не раскрывает пароль. | Passed |
| `Five_wrong_passwords_lock_account_and_block_correct_password` | Пятая ошибка блокирует вход, правильный пароль не обходит блокировку; LockoutEnd находится примерно через 15 минут, сессии нет. | Passed |
| `Totp_setup_requires_password_and_login_requires_second_factor` | Настройка требует текущего пароля, неверный код не включает 2FA; после подключения одного пароля недостаточно, верный TOTP создаёт сессию. | Passed |
| `Correct_password_does_not_reset_wrong_second_factor_attempts` | Повторный верный пароль перед неверным кодом не сбрасывает счётчик; пятая ошибка второго фактора блокирует вход. | Passed |
| `Expired_two_factor_challenge_cannot_create_session` | После сдвига внедрённых часов на 6 минут незавершённый вход не создаёт сессию. | Passed |
| `Logout_denies_candidate_operations` | После Logout запрещены добавление кандидата и перемещение списка. | Passed |

## Интеграционные тесты Data — 3

Источник: [DataIntegrationTests.cs](../tests/MayorElection.Tests/DataIntegrationTests.cs).
Префикс: `MayorElection.Tests.DataIntegrationTests.`.

| Имя теста | Что проверяет | Статус |
| --- | --- | --- |
| `Migration_persists_hierarchy_and_repository_filters_in_position_order` | Миграция создаёт три статуса; наследники восстанавливаются из SQLite правильными типами; репозиторий фильтрует и сортирует, участник комиссии хранится отдельно по типу. | Passed |
| `Database_rejects_duplicate_positions_and_transaction_rolls_back` | SQLite отклоняет повтор номера, а UnitOfWork откатывает и уже сохранённую в этой транзакции запись. | Passed |
| `Bootstrap_creates_admin_once_with_identity_hash_and_role` | Администратор создаётся однократно с ролью Admin, LockoutEnabled и проверяемым хешем случайного пароля; повторно реквизиты не выводятся. | Passed |

## Запуск

В Visual Studio: **Тест → Обозреватель тестов → Выполнить все**.
Для автоматизированной проверки:

```powershell
dotnet test MayorElection.sln -c Release --logger trx --results-directory artifacts/TestResults
dotnet test MayorElection.sln -c Release --filter FullyQualifiedName~MayorElection.Tests.UnitTests
```

TRX-файлы находятся в artifacts/TestResults и не включаются в Git.
Тесты сервисов не заменяют end-to-end проверку интерфейса и внешнего приложения-аутентификатора.
Тестовый генератор TOTP используется только в Tests; в приложении проверку выполняет Identity.

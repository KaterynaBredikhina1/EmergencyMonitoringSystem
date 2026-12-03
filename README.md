# Система моніторингу надзвичайних подій та оповіщення населення

Лабораторні роботи №2 та №3 з дисципліни **«Технології розробки програмного забезпечення»** (Варіант №1).

## Архітектура проєкту
Проєкт реалізовано на платформі **.NET 9 (C#)** з використанням багатошарової архітектури:
- **`EmergencyMonitoring.DAL`** — шар доступу до даних: сутності предметної області (`Sensor`, `Operator`, `Citizen`, `EmergencyEvent`, `AlertZone`, `Notification`, `EventStatus`), контекст **Entity Framework Core (SQLite)**, міграції бази даних, а також реалізація шаблонів **Repository** (`IRepository`, `Repository`, `EmergencyEventRepository`, `CitizenRepository`) та **Unit of Work** (`IUnitOfWork`, `UnitOfWork`).
- **`EmergencyMonitoring.BLL`** — шар бізнес-логіки (`EmergencyMonitoringService`), що реалізує основний сценарій використання **SC-01** (автоматичне виявлення перевищення критичних показників датчика, верифікація оператором, формування зони ураження та таргетована розсилка сповіщень населенню).
- **`EmergencyMonitoring.ConsoleApp`** — консольний застосунок для демонстрації виконання операцій сценарію та перевірки збереження результатів у базі даних.
- **`EmergencyMonitoring.Tests`** — проєкт модульного тестування (**xUnit + Moq**) за патерном **Arrange — Act — Assert (AAA)**:
  - `DAL/RepositoryTests.cs` — ізольовані модульні тести методів сховищ із моками `MonitoringDbContext` та `DbSet<T>`.
  - `BLL/EmergencyMonitoringServiceTests.cs` — модульні тести бізнес-логіки `EmergencyMonitoringService` із моками `IUnitOfWork` та репозиторіїв.

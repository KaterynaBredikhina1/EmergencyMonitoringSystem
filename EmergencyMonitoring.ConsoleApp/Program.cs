using System.Text;
using EmergencyMonitoring.BLL.Services;
using EmergencyMonitoring.DAL;
using EmergencyMonitoring.DAL.Entities;
using EmergencyMonitoring.DAL.UnitOfWork;
using Microsoft.EntityFrameworkCore;

Console.OutputEncoding = Encoding.UTF8;

using var context = new MonitoringDbContext();
// Перестворюємо БД із міграцій для чистої демонстрації
await context.Database.EnsureDeletedAsync();
await context.Database.MigrateAsync();

using var unitOfWork = new UnitOfWork(context);
var monitoringService = new EmergencyMonitoringService(unitOfWork);

Console.WriteLine("=== 1. Ініціалізація початкових довідників у БД ===");
var sensor = new Sensor
{
    Code = "SENS-CHEM-104",
    SensorType = "Хімічний (Аміак)",
    ThresholdValue = 20.0,
    Location = "Промзона, сектор Б"
};
var dutyOperator = new Operator
{
    FullName = "Коваленко О.І.",
    ShiftCode = "SHIFT-NIGHT-02"
};
var citizens = new[]
{
    new Citizen { FullName = "Бондаренко Марія", PhoneNumber = "+380671112233", District = "Дніпровський район" },
    new Citizen { FullName = "Шевченко Тарас", PhoneNumber = "+380504445566", District = "Дніпровський район" },
    new Citizen { FullName = "Мельник Іван", PhoneNumber = "+380937778899", District = "Оболонський район" }
};

await unitOfWork.Sensors.AddAsync(sensor);
await unitOfWork.Operators.AddAsync(dutyOperator);
foreach (var c in citizens)
    await unitOfWork.Citizens.AddAsync(c);
await unitOfWork.SaveAsync();

Console.WriteLine($"Зареєстровано датчик {sensor.Code} (поріг: {sensor.ThresholdValue} мг/м³), оператора та {citizens.Length} громадян.\n");

Console.WriteLine("=== 2. Сценарій SC-01 (Кроки 1-3): Отримання телеметрії ===");
double currentReading = 48.5;
Console.WriteLine($"Вхідний пакет від датчика {sensor.Code}: показник = {currentReading} мг/м³...");
var detectedEvent = await monitoringService.ProcessTelemetryAsync(sensor.Id, currentReading);

if (detectedEvent != null)
{
    Console.WriteLine($"[ТРИВОГА] Перевищення норми! Створено подію ID={detectedEvent.Id}, Статус: {detectedEvent.Status}\n");
}

Console.WriteLine("=== 3. Сценарій SC-01 (Кроки 4-9): Верифікація оператором та оповіщення ===");
var activeEvent = await monitoringService.VerifyAndAlertAsync(
    eventId: detectedEvent!.Id,
    operatorId: dutyOperator.Id,
    districtName: "Дніпровський район",
    radiusKm: 3.5,
    instructionMessage: "Щільно зачиніть вікна та перейдіть в укриття!"
);

Console.WriteLine($"Оператор {activeEvent.Operator?.FullName} підтвердив подію. Новий статус: {activeEvent.Status}");
Console.WriteLine($"Створено зону ураження: {activeEvent.AlertZone?.DistrictName} (радіус {activeEvent.AlertZone?.RadiusKm} км)");
Console.WriteLine($"Розіслано таргетованих сповіщень мешканцям району: {activeEvent.Notifications.Count}");
foreach (var n in activeEvent.Notifications)
{
    Console.WriteLine($"  -> Кому ID={n.CitizenId} | Канал: {n.Channel} | Доставлено: {n.IsDelivered} | Текст: {n.MessageText}");
}

Console.WriteLine("\n=== 4. Перевірка збережених даних у базі даних SQLite ===");
var activeEventsFromDb = await monitoringService.GetActiveEventsAsync();
Console.WriteLine($"Кількість активних подій у БД: {activeEventsFromDb.Count()}");

await monitoringService.UpdateEventStatusAsync(activeEvent.Id, EventStatus.Localized);
var updatedEvent = await unitOfWork.EmergencyEvents.GetByIdAsync(activeEvent.Id);
Console.WriteLine($"Після роботи служб ДСНС статус події оновлено на: {updatedEvent?.Status}");

using EmergencyMonitoring.BLL.Services;
using EmergencyMonitoring.DAL.Entities;
using EmergencyMonitoring.DAL.Repositories;
using EmergencyMonitoring.DAL.UnitOfWork;
using Moq;

namespace EmergencyMonitoring.Tests.BLL;

public class EmergencyMonitoringServiceTests
{
    private readonly Mock<IUnitOfWork> _mockUnitOfWork;
    private readonly Mock<IRepository<Sensor>> _mockSensorRepo;
    private readonly Mock<IRepository<Operator>> _mockOperatorRepo;
    private readonly Mock<ICitizenRepository> _mockCitizenRepo;
    private readonly Mock<IEmergencyEventRepository> _mockEventRepo;
    private readonly Mock<IRepository<AlertZone>> _mockAlertZoneRepo;
    private readonly Mock<IRepository<Notification>> _mockNotificationRepo;
    private readonly EmergencyMonitoringService _service;

    public EmergencyMonitoringServiceTests()
    {
        _mockUnitOfWork = new Mock<IUnitOfWork>();
        _mockSensorRepo = new Mock<IRepository<Sensor>>();
        _mockOperatorRepo = new Mock<IRepository<Operator>>();
        _mockCitizenRepo = new Mock<ICitizenRepository>();
        _mockEventRepo = new Mock<IEmergencyEventRepository>();
        _mockAlertZoneRepo = new Mock<IRepository<AlertZone>>();
        _mockNotificationRepo = new Mock<IRepository<Notification>>();

        _mockUnitOfWork.Setup(u => u.Sensors).Returns(_mockSensorRepo.Object);
        _mockUnitOfWork.Setup(u => u.Operators).Returns(_mockOperatorRepo.Object);
        _mockUnitOfWork.Setup(u => u.Citizens).Returns(_mockCitizenRepo.Object);
        _mockUnitOfWork.Setup(u => u.EmergencyEvents).Returns(_mockEventRepo.Object);
        _mockUnitOfWork.Setup(u => u.AlertZones).Returns(_mockAlertZoneRepo.Object);
        _mockUnitOfWork.Setup(u => u.Notifications).Returns(_mockNotificationRepo.Object);

        _service = new EmergencyMonitoringService(_mockUnitOfWork.Object);
    }

    [Fact]
    public async Task ProcessTelemetryAsync_ValueExceedsThreshold_CreatesRegisteredEvent()
    {
        // Arrange
        var sensor = new Sensor
        {
            Id = 1,
            Code = "SENS-CHEM-104",
            SensorType = "Хімічний (Аміак)",
            ThresholdValue = 20.0,
            Location = "Промзона, сектор Б"
        };
        _mockSensorRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(sensor);

        // Act
        var result = await _service.ProcessTelemetryAsync(sensorId: 1, measuredValue: 45.0);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(EventStatus.Registered, result.Status);
        Assert.Equal(45.0, result.MeasuredValue);
        Assert.Equal(1, result.SensorId);
        _mockEventRepo.Verify(r => r.AddAsync(It.IsAny<EmergencyEvent>()), Times.Once);
        _mockUnitOfWork.Verify(u => u.SaveAsync(), Times.Once);
    }

    [Fact]
    public async Task ProcessTelemetryAsync_ValueWithinNormalRange_ReturnsNullAndDoesNotSave()
    {
        // Arrange
        var sensor = new Sensor { Id = 1, ThresholdValue = 20.0 };
        _mockSensorRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(sensor);

        // Act
        var result = await _service.ProcessTelemetryAsync(sensorId: 1, measuredValue: 15.0);

        // Assert
        Assert.Null(result);
        _mockEventRepo.Verify(r => r.AddAsync(It.IsAny<EmergencyEvent>()), Times.Never);
        _mockUnitOfWork.Verify(u => u.SaveAsync(), Times.Never);
    }

    [Fact]
    public async Task ProcessTelemetryAsync_UnknownSensorId_ThrowsArgumentException()
    {
        // Arrange
        _mockSensorRepo.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Sensor?)null);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() =>
            _service.ProcessTelemetryAsync(sensorId: 999, measuredValue: 50.0));
    }

    [Fact]
    public async Task VerifyAndAlertAsync_ValidEventAndOperator_ActivatesEventCreatesZoneAndNotifiesCitizens()
    {
        // Arrange
        var emergencyEvent = new EmergencyEvent
        {
            Id = 5,
            Title = "Витік аміаку",
            Status = EventStatus.Registered
        };
        var dutyOperator = new Operator { Id = 2, FullName = "Коваленко О.І." };
        var districtCitizens = new List<Citizen>
        {
            new() { Id = 10, FullName = "Бондаренко Марія", District = "Дніпровський район" },
            new() { Id = 11, FullName = "Шевченко Тарас", District = "Дніпровський район" }
        };

        _mockEventRepo.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(emergencyEvent);
        _mockOperatorRepo.Setup(r => r.GetByIdAsync(2)).ReturnsAsync(dutyOperator);
        _mockCitizenRepo.Setup(r => r.GetByDistrictAsync("Дніпровський район")).ReturnsAsync(districtCitizens);
        _mockEventRepo.Setup(r => r.GetEventWithDetailsAsync(5)).ReturnsAsync(emergencyEvent);

        // Act
        var result = await _service.VerifyAndAlertAsync(
            eventId: 5,
            operatorId: 2,
            districtName: "Дніпровський район",
            radiusKm: 3.5,
            instructionMessage: "Перейдіть в укриття!");

        // Assert
        Assert.Equal(EventStatus.Active, result.Status);
        Assert.Equal(2, result.OperatorId);
        _mockAlertZoneRepo.Verify(r => r.AddAsync(It.Is<AlertZone>(z =>
            z.DistrictName == "Дніпровський район" && z.RadiusKm == 3.5)), Times.Once);
        _mockNotificationRepo.Verify(r => r.AddAsync(It.IsAny<Notification>()), Times.Exactly(2));
        _mockEventRepo.Verify(r => r.Update(emergencyEvent), Times.Once);
        _mockUnitOfWork.Verify(u => u.SaveAsync(), Times.Once);
    }

    [Fact]
    public async Task RejectFalseAlarmAsync_ValidEvent_SetsStatusToRejected()
    {
        // Arrange
        var emergencyEvent = new EmergencyEvent { Id = 8, Status = EventStatus.Registered };
        _mockEventRepo.Setup(r => r.GetByIdAsync(8)).ReturnsAsync(emergencyEvent);

        // Act
        var result = await _service.RejectFalseAlarmAsync(eventId: 8, operatorId: 3);

        // Assert
        Assert.Equal(EventStatus.Rejected, result.Status);
        Assert.Equal(3, result.OperatorId);
        _mockEventRepo.Verify(r => r.Update(emergencyEvent), Times.Once);
        _mockUnitOfWork.Verify(u => u.SaveAsync(), Times.Once);
    }

    [Fact]
    public async Task UpdateEventStatusAsync_ValidEvent_UpdatesStatusAndSaves()
    {
        // Arrange
        var emergencyEvent = new EmergencyEvent { Id = 12, Status = EventStatus.Active };
        _mockEventRepo.Setup(r => r.GetByIdAsync(12)).ReturnsAsync(emergencyEvent);

        // Act
        var result = await _service.UpdateEventStatusAsync(eventId: 12, newStatus: EventStatus.Localized);

        // Assert
        Assert.Equal(EventStatus.Localized, result.Status);
        _mockEventRepo.Verify(r => r.Update(emergencyEvent), Times.Once);
        _mockUnitOfWork.Verify(u => u.SaveAsync(), Times.Once);
    }
}

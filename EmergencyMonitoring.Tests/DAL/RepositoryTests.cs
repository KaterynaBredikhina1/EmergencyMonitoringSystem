using EmergencyMonitoring.DAL;
using EmergencyMonitoring.DAL.Entities;
using EmergencyMonitoring.DAL.Repositories;
using Moq;

namespace EmergencyMonitoring.Tests.DAL;

public class RepositoryTests
{
    [Fact]
    public async Task AddAsync_ValidSensor_AddsEntityToDbSet()
    {
        // Arrange
        var sensorsData = new List<Sensor>();
        var mockDbSet = DbSetMockHelper.CreateMockDbSet(sensorsData);
        var mockContext = new Mock<MonitoringDbContext>();
        mockContext.Setup(c => c.Set<Sensor>()).Returns(mockDbSet.Object);

        var repository = new Repository<Sensor>(mockContext.Object);
        var newSensor = new Sensor
        {
            Id = 1,
            Code = "SENS-RAD-01",
            SensorType = "Радіаційний",
            ThresholdValue = 0.30,
            Location = "Сектор А"
        };

        // Act
        await repository.AddAsync(newSensor);

        // Assert
        mockDbSet.Verify(m => m.AddAsync(newSensor, It.IsAny<CancellationToken>()), Times.Once);
        Assert.Single(sensorsData);
        Assert.Equal("SENS-RAD-01", sensorsData[0].Code);
    }

    [Fact]
    public async Task GetByIdAsync_ExistingId_ReturnsExpectedOperator()
    {
        // Arrange
        var expectedOperator = new Operator { Id = 7, FullName = "Петренко І.В.", ShiftCode = "DAY-01" };
        var mockDbSet = DbSetMockHelper.CreateMockDbSet(new List<Operator> { expectedOperator });
        mockDbSet.Setup(m => m.FindAsync(7)).ReturnsAsync(expectedOperator);

        var mockContext = new Mock<MonitoringDbContext>();
        mockContext.Setup(c => c.Set<Operator>()).Returns(mockDbSet.Object);

        var repository = new Repository<Operator>(mockContext.Object);

        // Act
        var result = await repository.GetByIdAsync(7);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Петренко І.В.", result.FullName);
        mockDbSet.Verify(m => m.FindAsync(7), Times.Once);
    }

    [Fact]
    public void Remove_ExistingCitizen_DeletesEntityFromDbSet()
    {
        // Arrange
        var citizen = new Citizen { Id = 3, FullName = "Сидоренко О.П.", District = "Печерський" };
        var citizensData = new List<Citizen> { citizen };
        var mockDbSet = DbSetMockHelper.CreateMockDbSet(citizensData);

        var mockContext = new Mock<MonitoringDbContext>();
        mockContext.Setup(c => c.Set<Citizen>()).Returns(mockDbSet.Object);

        var repository = new Repository<Citizen>(mockContext.Object);

        // Act
        repository.Remove(citizen);

        // Assert
        mockDbSet.Verify(m => m.Remove(citizen), Times.Once);
        Assert.Empty(citizensData);
    }

    [Fact]
    public void Update_ModifiedEmergencyEvent_CallsDbSetUpdate()
    {
        // Arrange
        var emergencyEvent = new EmergencyEvent { Id = 10, Title = "Пожежа", Status = EventStatus.Active };
        var mockDbSet = DbSetMockHelper.CreateMockDbSet(new List<EmergencyEvent> { emergencyEvent });

        var mockContext = new Mock<MonitoringDbContext>();
        mockContext.Setup(c => c.Set<EmergencyEvent>()).Returns(mockDbSet.Object);

        var repository = new EmergencyEventRepository(mockContext.Object);
        emergencyEvent.Status = EventStatus.Localized;

        // Act
        repository.Update(emergencyEvent);

        // Assert
        mockDbSet.Verify(m => m.Update(emergencyEvent), Times.Once);
    }
}

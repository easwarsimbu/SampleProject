using Xunit;

namespace StatsApi.Tests;

public class StatsServiceTests
{
    [Fact]
    public void IsReady_ReturnsTrue()
    {
        // Arrange
        var service = new StatsService();

        // Act
        var result = service.IsReady();

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void GetStatistics_ReturnsValidStatistics()
    {
        // Arrange
        var service = new StatsService();

        // Act
        var result = service.GetStatistics();

        // Assert
        Assert.NotNull(result);
        
        var resultType = result.GetType();
        var totalOrdersProp = resultType.GetProperty("totalOrders");
        Assert.NotNull(totalOrdersProp);
        
        var totalOrders = (int)totalOrdersProp.GetValue(result)!;
        Assert.True(totalOrders > 0);
    }

    [Fact]
    public void GetStatistics_ReturnsOrdersByStatus()
    {
        // Arrange
        var service = new StatsService();

        // Act
        var result = service.GetStatistics();

        // Assert
        var resultType = result.GetType();
        var ordersByStatusProp = resultType.GetProperty("ordersByStatus");
        Assert.NotNull(ordersByStatusProp);
        
        var ordersByStatus = ordersByStatusProp.GetValue(result);
        Assert.NotNull(ordersByStatus);
    }

    [Fact]
    public void GetStatistics_CalculatesAverageAmount()
    {
        // Arrange
        var service = new StatsService();

        // Act
        var result = service.GetStatistics();

        // Assert
        var resultType = result.GetType();
        var averageAmountProp = resultType.GetProperty("averageAmount");
        Assert.NotNull(averageAmountProp);
        
        var averageAmount = (decimal)averageAmountProp.GetValue(result)!;
        Assert.True(averageAmount > 0);
    }
}

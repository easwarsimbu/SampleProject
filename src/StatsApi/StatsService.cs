namespace StatsApi;

public interface IStatsService
{
    bool IsReady();
    object GetStatistics();
}

public class StatsService : IStatsService
{
    private readonly List<OrderData> _orders;
    private bool _isReady = true;

    public StatsService()
    {
        // Simulate an in-memory dataset
        _orders = new List<OrderData>
        {
            new OrderData { Id = 1, Status = "Completed", Amount = 150.50m, OrderDate = DateTime.UtcNow.AddDays(-10) },
            new OrderData { Id = 2, Status = "Pending", Amount = 250.75m, OrderDate = DateTime.UtcNow.AddDays(-8) },
            new OrderData { Id = 3, Status = "Completed", Amount = 99.99m, OrderDate = DateTime.UtcNow.AddDays(-5) },
            new OrderData { Id = 4, Status = "Cancelled", Amount = 75.00m, OrderDate = DateTime.UtcNow.AddDays(-3) },
            new OrderData { Id = 5, Status = "Completed", Amount = 300.00m, OrderDate = DateTime.UtcNow.AddDays(-2) },
            new OrderData { Id = 6, Status = "Pending", Amount = 120.25m, OrderDate = DateTime.UtcNow.AddDays(-1) },
            new OrderData { Id = 7, Status = "Completed", Amount = 450.00m, OrderDate = DateTime.UtcNow },
        };
    }

    public bool IsReady()
    {
        return _isReady;
    }

    public object GetStatistics()
    {
        var totalOrders = _orders.Count;
        var averageAmount = _orders.Average(o => o.Amount);
        var totalAmount = _orders.Sum(o => o.Amount);
        var statusCounts = _orders
            .GroupBy(o => o.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToList();

        var p95Amount = CalculatePercentile(_orders.Select(o => o.Amount).ToList(), 95);

        return new
        {
            totalOrders,
            averageAmount = Math.Round(averageAmount, 2),
            totalAmount = Math.Round(totalAmount, 2),
            p95Amount = Math.Round(p95Amount, 2),
            ordersByStatus = statusCounts
        };
    }

    private decimal CalculatePercentile(List<decimal> values, int percentile)
    {
        if (values.Count == 0) return 0;
        
        var sorted = values.OrderBy(v => v).ToList();
        var index = (int)Math.Ceiling((percentile / 100.0) * sorted.Count) - 1;
        index = Math.Max(0, Math.Min(index, sorted.Count - 1));
        
        return sorted[index];
    }
}

public class OrderData
{
    public int Id { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime OrderDate { get; set; }
}

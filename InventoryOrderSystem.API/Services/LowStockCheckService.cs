using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;
using InventoryOrderSystem.Core;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace InventoryOrderSystem.API.Services;
public class LowStockCheckService : BackgroundService {
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<LowStockCheckService> _logger;
    public LowStockCheckService(IServiceProvider serviceProvider, ILogger<LowStockCheckService> logger) {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }
    protected override async Task ExecuteAsync(CancellationToken stoppingToken) {
        while (!stoppingToken.IsCancellationRequested) {
            _logger.LogInformation("Checking for low stock products...");
            using (var scope = _serviceProvider.CreateScope()) {
                var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                var lowStockProducts = await context.Products.Where(p => p.Stock < 5).ToListAsync(stoppingToken);
                foreach (var product in lowStockProducts) {
                    _logger.LogWarning("Product {Name} is low on stock: {Stock}", product.Name, product.Stock);
                }
            }
            await Task.Delay(TimeSpan.FromMinutes(10), stoppingToken);
        }
    }
}

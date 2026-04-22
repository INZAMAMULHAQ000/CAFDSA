using BlazorApp1.Data;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp1.Services;

public class PpmActivationService : BackgroundService
{
    private readonly IDbContextFactory<CafmDbContext> _dbFactory;
    private readonly ILogger<PpmActivationService> _logger;

    public PpmActivationService(IDbContextFactory<CafmDbContext> dbFactory, ILogger<PpmActivationService> logger)
    {
        _dbFactory = dbFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("PPM Activation Service is starting.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ActivateScheduledWorkOrders();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while activating scheduled work orders.");
            }

            // Check every hour
            await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
        }
    }

    private async Task ActivateScheduledWorkOrders()
    {
        using var context = _dbFactory.CreateDbContext();
        
        // Find Scheduled PPM WOs where ScheduledDate is today or past
        var now = DateTime.Now;
        var toActivate = await context.WorkOrders
            .Where(w => w.Status == "Scheduled" && w.ServType == "PPM" && w.ScheduledDate <= now)
            .ToListAsync();

        if (toActivate.Count > 0)
        {
            _logger.LogInformation("Activating {Count} scheduled PPM work orders.", toActivate.Count);
            
            foreach (var wo in toActivate)
            {
                wo.Status = "Open";
                // You could also trigger notifications here
            }

            await context.SaveChangesAsync();
        }
    }
}

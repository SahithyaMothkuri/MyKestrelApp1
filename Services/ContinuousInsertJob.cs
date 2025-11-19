using Microsoft.Extensions.Hosting;
using MyKestrelApp.Data;

namespace MyKestrelApp.Services
{
    public class ContinuousInsertJob : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private int _counter = 1;

        public ContinuousInsertJob(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                db.CounterRecords.Add(new CounterRecord
                {
                    Value = _counter++,
                    CreatedAt = DateTime.Now
                });

                await db.SaveChangesAsync();

                Console.WriteLine($"[Continuous Insert] Inserted Value: {_counter - 1}");

                await Task.Delay(1000, stoppingToken); // inserts every 1 second
            }
        }
    }
}

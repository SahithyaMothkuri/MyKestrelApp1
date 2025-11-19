using Microsoft.Extensions.Hosting;

namespace MyKestrelApp.Services
{
    public class FiveMinuteJob : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                Console.WriteLine($"[5-Min Job] Running at: {DateTime.Now}");
                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
            }
        }
    }
}

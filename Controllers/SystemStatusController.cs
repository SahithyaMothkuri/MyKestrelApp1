using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace MyKestrelApp.Controllers
{
    [ApiController]
    [Route("api/system")]
    public class SystemStatusController : ControllerBase
    {
        [HttpGet("status")]
        public IActionResult GetStatus()
        {
            var cpu = GetCpuUsage();
            var ram = GetRamUsage();

            return Ok(new
            {
                Machine = Environment.MachineName,
                CPU_Usage = cpu + "%",
                RAM_Usage_MB = ram,
                Time = DateTime.Now
            });
        }

        private float GetCpuUsage()
        {
            var cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
            cpuCounter.NextValue();
            Thread.Sleep(500);
            return cpuCounter.NextValue();
        }

        private float GetRamUsage()
        {
            var ramCounter = new PerformanceCounter("Memory", "Available MBytes");
            return ramCounter.NextValue();
        }
    }
}

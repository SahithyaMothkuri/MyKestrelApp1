using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace MyKestrelApp.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<CounterRecord> CounterRecords { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
    }
}

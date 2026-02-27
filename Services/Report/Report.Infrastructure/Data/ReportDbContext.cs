using Microsoft.EntityFrameworkCore;

namespace Report.Infrastructure.Data
{
    public class ReportDbContext : DbContext
    {
        public ReportDbContext(DbContextOptions<ReportDbContext> options) : base(options)
        {
        }
    }
}

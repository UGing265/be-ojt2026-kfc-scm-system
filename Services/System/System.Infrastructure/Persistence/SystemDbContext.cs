using Microsoft.EntityFrameworkCore;

namespace System.Infrastructure.Persistence
{
    public class SystemDbContext : DbContext
    {
        public SystemDbContext(DbContextOptions<SystemDbContext> options) : base(options)
        {
        }
    }
}

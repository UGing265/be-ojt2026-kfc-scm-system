using Microsoft.EntityFrameworkCore;

namespace Retail.Infrastructure.Persistence
{
    public class RetailDbContext : DbContext
    {
        public RetailDbContext(DbContextOptions<RetailDbContext> options) : base(options)
        {
        }
    }
}

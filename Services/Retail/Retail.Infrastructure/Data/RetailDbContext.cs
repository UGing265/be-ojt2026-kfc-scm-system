using Microsoft.EntityFrameworkCore;

namespace Retail.Infrastructure.Data
{
    public class RetailDbContext : DbContext
    {
        public RetailDbContext(DbContextOptions<RetailDbContext> options) : base(options)
        {
        }
    }
}

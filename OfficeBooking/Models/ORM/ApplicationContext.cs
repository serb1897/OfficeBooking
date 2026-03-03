using Microsoft.EntityFrameworkCore;

namespace OfficeBooking.Models.ORM
{
    public class ApplicationContext : DbContext
    {
        public ApplicationContext(DbContextOptions<ApplicationContext> options) : base(options) { }

        public DbSet<Room> Rooms => Set<Room>();
        public DbSet<Reserve> Reserves => Set<Reserve>();
        public DbSet<Employee> Employees => Set<Employee>();
        public DbSet<Office> Offices => Set<Office>();
    }
}
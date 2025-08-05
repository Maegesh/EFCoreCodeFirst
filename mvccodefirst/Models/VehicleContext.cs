using Microsoft.EntityFrameworkCore;
namespace mvccodefirst.Models
{
    public class VehicleContext : DbContext
    {
        public VehicleContext(DbContextOptions<VehicleContext> options) : base(options)
        {
        }
        public DbSet<Car> Cars { get; set; }
        public DbSet<Bike> Bikes { get; set; }
    }
}

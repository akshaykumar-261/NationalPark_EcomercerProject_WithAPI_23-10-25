using Microsoft.EntityFrameworkCore;
using NationalPark_EcomercerProject_WithAPI_23_10_25.Model;

namespace NationalPark_EcomercerProject_WithAPI_23_10_25.Data_Access
{
    public class ApplicationDbContext :DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options):base(options)

        {
            
        }
        public DbSet<NationalPark> NationalParks { get; set; }
        public DbSet<Trail> Trails { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Booking> Bookings { get; set; }
    }
}

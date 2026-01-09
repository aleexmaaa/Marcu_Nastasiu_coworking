using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Marcu_Nastasiu_Coworking.Models;

namespace Marcu_Nastasiu_Coworking.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Member> Members { get; set; } = default!;
        public DbSet<Space> Spaces { get; set; } = default!;
        public DbSet<Equipment> Equipment { get; set; } = default!;
    }
}

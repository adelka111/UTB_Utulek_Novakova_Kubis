using UTB.Utulek.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using UTB.Utulek.Infrastructure.Database.Configuration;
using UTB.Utulek.Infrastructure.Database.Seeding;
using UTB.Utulek.Infrastructure.Identity;

namespace UTB.Utulek.Infrastructure.Database;

public class UtulekDbContext : IdentityDbContext<ApplicationUser>
{
    public DbSet<Animal> Animals { get; set; }
    public DbSet<Species> Species { get; set; }
    public DbSet<VirtualAdoption> VirtualAdoptions { get; set; }
    public DbSet<AnimalUpdate> AnimalUpdates { get; set; }

    public UtulekDbContext(DbContextOptions options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new VirtualAdoptionConfiguration());

        SpeciesInit speciesInit = new SpeciesInit();
        modelBuilder.Entity<Species>().HasData(speciesInit.GetSpecies());

        AnimalInit animalInit = new AnimalInit();
        modelBuilder.Entity<Animal>().HasData(animalInit.GetAnimals());

        RoleInit roleInit = new RoleInit();
        modelBuilder.Entity<IdentityRole>().HasData(roleInit.GetRoles());

        UserInit userInit = new UserInit();
        modelBuilder.Entity<ApplicationUser>().HasData(userInit.GetUsers());

        UserRoleInit userRoleInit = new UserRoleInit();
        modelBuilder.Entity<IdentityUserRole<string>>().HasData(userRoleInit.GetUserRoles());
    }
}
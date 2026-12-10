using API.Models;
using Microsoft.EntityFrameworkCore;

namespace API.Data;

public class DataContext(DbContextOptions<DataContext> options) : DbContext(options)
{
    // Propertyn nimestä tulee tietokantataulun nimi.
    // Tässä siis Users.
    public DbSet<AppUser> Users { get; set; }

    public DbSet<Exercise> Exercises { get; set; }

    public DbSet<AppUserWorkout> AppUserWorkouts { get; set; }

    public DbSet<AppUserWorkoutSet> AppUserWorkoutSets { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Ignore jättää modelin pois tietokannasta (ja migraatioista).
        // Pelkkä DbSetin poistaminen ei riitä, koska EF löytää modelin myös
        // muiden modelien navigaatiopropertyjen kautta.
        //
        // Esimerkki: poista kommentti alta, niin LogEntries-taulu ei tule
        // seuraavaan migraatioon (dotnet ef migrations add ...)
        
        //modelBuilder.Ignore<Exercise>();
        //modelBuilder.Ignore<AppUserWorkout>();
        //modelBuilder.Ignore<AppUserWorkoutSet>(); 
    }
}
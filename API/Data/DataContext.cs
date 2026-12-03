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

}
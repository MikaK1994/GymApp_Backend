using Microsoft.EntityFrameworkCore;

namespace API.Models
{
    // Käyttäjänimen pitää olla yksilöllinen: kahta samaa käyttäjänimeä ei ole järkeä olla
    [Index(nameof(Username), IsUnique = true)]
    public class AppUser
    {
        // Muista käyttää Id-propertysta juuri tätä nimeä.
        // EF Core tekee Id-nimisestä propertysta automaattisesti
        // tietokantataulun perusavaimen
        public int Id { get; set; }

        public required string Username { get; set; }

        public required string Role { get; set; }

        public required string HashedPassword { get; set; }

        public required string Email { get; set; }

        public ICollection<AppUserWorkout> AppUserWorkouts { get; set; } = new List<AppUserWorkout>();
    }
}
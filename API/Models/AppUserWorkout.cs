using Microsoft.EntityFrameworkCore;

namespace API.Models
{
    public class AppUserWorkout
    {
        // Muista käyttää Id-propertysta juuri tätä nimeä.
        // EF Core tekee Id-nimisestä propertysta automaattisesti
        // tietokantataulun perusavaimen
        public int Id { get; set; }

        public required string Name { get; set; }

        public string? Description { get; set; }

        // Tämä on viiteavain (foreign key).
        // Nimeämiskäytäntö on <Navigaatioproperty><Perusavain>,
        // eli AppUser + Id = AppUserId.
        // Kun noudatat sitä, EF Core tunnistaa relaation automaattisesti.
        public int AppUserId { get; set; }

        // Tämä on navigaatioproperty.
        // Sitä EI ole tietokannassa sarakkeena — se on olemassa
        // vain koodissa, jotta pääset käyttäjään käsiksi nimikkeen kautta.
        public AppUser? AppUser { get; set; }

        public ICollection<AppUserWorkoutSet> WorkoutSets { get; set; } = new List<AppUserWorkoutSet>();
    }
}
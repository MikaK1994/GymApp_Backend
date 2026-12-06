using Microsoft.EntityFrameworkCore;

namespace API.Models
{
    public class AppUserWorkoutSet
    {
        // Muista käyttää Id-propertysta juuri tätä nimeä.
        // EF Core tekee Id-nimisestä propertysta automaattisesti
        // tietokantataulun perusavaimen
        public int Id { get; set; }

        public required int Sets { get; set; }

        public required int Reps { get; set; }

        public required int AppUserWorkoutId { get; set; }

        public required int ExerciseId { get; set; }

        // Tämä on navigaatioproperty.
        // Sitä EI ole tietokannassa sarakkeena — se on olemassa
        // vain koodissa, jotta pääset käyttäjään käsiksi nimikkeen kautta.
        public AppUserWorkout? AppUserWorkout { get; set; }
        public Exercise? Exercise { get; set; }
    }
}
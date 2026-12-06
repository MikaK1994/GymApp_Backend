using Microsoft.EntityFrameworkCore;

namespace API.Models
{
    // Harjoituksen nimen pitää olla yksilöllinen: kahta samaa harjoituksen nimeä ei ole järkeä olla
    [Index(nameof(ExerciseName), IsUnique = true)]
    public class Exercise
    {
        // Muista käyttää Id-propertysta juuri tätä nimeä.
        // EF Core tekee Id-nimisestä propertysta automaattisesti
        // tietokantataulun perusavaimen
        public int Id { get; set; }

        public required string ExerciseName { get; set; }

        public required string MuscleGroup { get; set; }

        public ICollection<AppUserWorkoutSet> WorkoutSets { get; set; } = new List<AppUserWorkoutSet>();

    }
}
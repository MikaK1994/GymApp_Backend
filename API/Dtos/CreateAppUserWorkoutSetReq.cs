using System.ComponentModel.DataAnnotations;

namespace API.Dtos
{
    // Tämä lähtee ulos rajapinnasta
    public class CreateAppUserWorkoutSetReq
    {
        [Required(ErrorMessage = "Sets are required")]
        [Range(1, int.MaxValue, ErrorMessage = "Sets must be at least 1")]
        public required int Sets{ get; set; }

        [Required(ErrorMessage = "Reps are required")]
        [Range(1, int.MaxValue, ErrorMessage = "Reps must be at least 1")]
        public required int Reps { get; set; }

        [Required(ErrorMessage = "Workout ID is required")]
        public required int AppUserWorkoutId { get; set; }

        [Required(ErrorMessage = "Exercise ID is required")]
        public required int ExerciseId { get; set; }

    }
}
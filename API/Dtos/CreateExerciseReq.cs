using System.ComponentModel.DataAnnotations;

namespace API.Dtos
{
    // Tämä tulee sisään rajapintaan
    public class CreateExerciseReq
    {
        [Required(ErrorMessage = "Exercise name is required")]
        [MinLength(2, ErrorMessage = "Exercise name must be at least 2 characters")]
        [MaxLength(50, ErrorMessage = "Exercise name can be at most 50 characters")]
        public required string Exercisename { get; set; }

        [Required(ErrorMessage = "Muscle group is required")]
        [MinLength(2, ErrorMessage = "Muscle group must be at least 2 characters")]
        [MaxLength(50, ErrorMessage = "Muscle group can be at most 50 characters")]
        public required string Musclegroup { get; set; }
    }
}
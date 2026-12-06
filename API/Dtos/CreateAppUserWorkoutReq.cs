using System.ComponentModel.DataAnnotations;

namespace API.Dtos
{
    // Tämä tulee sisään rajapintaan
    public class CreateAppUserWorkoutReq
    {
        [Required(ErrorMessage = "Exercise name is required")]
        [MinLength(2, ErrorMessage = "Exercise name must be at least 2 characters")]
        [MaxLength(50, ErrorMessage = "Exercise name can be at most 50 characters")]
        public required string Name { get; set; }

        [Required(ErrorMessage = "Description is required")]
        [MinLength(2, ErrorMessage = "Description must be at least 2 characters")]
        [MaxLength(200, ErrorMessage = "Description can be at most 200 characters")]
        public required string Description { get; set; }
        
        [Required(ErrorMessage = "User ID is required")]
        public required int AppUserId { get; set; }
    }
}
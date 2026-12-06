namespace API.Dtos
{
    // Tämä lähtee ulos rajapinnasta
    public class AppUserWorkoutSetDto
    {
        // Tämä lähtee ulos rajapinnasta
        public int Id { get; set; }
        
        public required int Sets{ get; set; }

        public required int Reps { get; set; }

    }
}
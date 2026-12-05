namespace API.Dtos
{
    // Tämä lähtee ulos rajapinnasta
    public class AppUserWorkoutDto
    {
        // Tämä lähtee ulos rajapinnasta
        public int Id { get; set; }
        
        public required string Name { get; set; }

        public required string Description { get; set; }

    }
}
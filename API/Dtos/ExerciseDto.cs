namespace API.Dtos
{
    // Tämä lähtee ulos rajapinnasta
    public class ExerciseDto
    {
        // Tämä lähtee ulos rajapinnasta
        public int Id { get; set; }
        
        public required string Exercisename { get; set; }

        public required string Musclegroup { get; set; }

    }
}

namespace API.Dtos
{
    // Tämä lähtee ulos rajapinnasta
    public class AppUserDto
    {
        // Tämä lähtee ulos rajapinnasta
        public int Id { get; set; }
        
        public required string Username { get; set; }

        public required string Email { get; set; }

        public required string Role { get; set; }
    }
}
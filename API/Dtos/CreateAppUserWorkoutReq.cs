using System.ComponentModel.DataAnnotations;

namespace API.Dtos
{
    // Tämä tulee sisään rajapintaan
    public class CreateAppUserWorkoutReq
    {
        [Required(ErrorMessage = "Harjoituksen nimi on pakollinen")]
        [MinLength(2, ErrorMessage = "Harjoituksen nimen pitää olla vähintään 2 merkkiä")]
        [MaxLength(50, ErrorMessage = "Harjoituksen nimi saa olla enintään 50 merkkiä")]
        public required string Name { get; set; }

        [Required(ErrorMessage = "Kuvaus on pakollinen")]
        [MinLength(2, ErrorMessage = "Kuvauksen pitää olla vähintään 2 merkkiä")]
        [MaxLength(200, ErrorMessage = "Kuvaus saa olla enintään 200 merkkiä")]
        public required string Description { get; set; }
        
        [Required(ErrorMessage = "Käyttäjän ID on pakollinen")]
        public required int AppUserId { get; set; }
    }
}
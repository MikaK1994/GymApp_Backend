
using System.ComponentModel.DataAnnotations;

namespace API.Dtos
{
    // Tämä tulee sisään rajapintaan
    public class CreateAppUserReq
    {
        [Required(ErrorMessage = "Käyttäjänimi on pakollinen")]
        [MinLength(2, ErrorMessage = "Käyttäjänimen pitää olla vähintään 2 merkkiä")]
        [MaxLength(50, ErrorMessage = "Käyttäjänimi saa olla enintään 50 merkkiä")]
        public required string Username { get; set; }

        [Required(ErrorMessage = "Sähköposti on pakollinen")]
        [EmailAddress(ErrorMessage = "Virheellinen sähköpostiosoite")]
        public required string Email { get; set; }

        [Required(ErrorMessage = "Salasana on pakollinen")]
        [MinLength(6, ErrorMessage = "Salasanan pitää olla vähintään 6 merkkiä")]
        public required string Password { get; set; }

        public required string Role { get; set; }
    }
}
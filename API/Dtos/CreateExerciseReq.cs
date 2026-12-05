using System.ComponentModel.DataAnnotations;

namespace API.Dtos
{
    // Tämä tulee sisään rajapintaan
    public class CreateExerciseReq
    {
        [Required(ErrorMessage = "Harjoituksen nimi on pakollinen")]
        [MinLength(2, ErrorMessage = "Harjoituksen nimen pitää olla vähintään 2 merkkiä")]
        [MaxLength(50, ErrorMessage = "Harjoituksen nimi saa olla enintään 50 merkkiä")]
        public required string Exercisename { get; set; }

        [Required(ErrorMessage = "Lihasryhmä on pakollinen")]
        [MinLength(2, ErrorMessage = "Lihasryhmän pitää olla vähintään 2 merkkiä")]
        [MaxLength(50, ErrorMessage = "Lihasryhmä saa olla enintään 50 merkkiä")]
        public required string Musclegroup { get; set; }
    }
}
using API.Dtos;
using API.Models;
using AutoMapper;

namespace API.Profiles
{
    public class ExerciseProfile : Profile
    {
        public ExerciseProfile()
        {
            // tässä määritellään, mistä-> mihin mäppäys tehdään
            // eli pystymme nyt luomaan automapperin avulla automaattisesti
            // Exercise-tyyppisistä instansseista ExerciseDto-tyyppisiä instansseja
            CreateMap<Exercise, ExerciseDto>();
        }
    }
}
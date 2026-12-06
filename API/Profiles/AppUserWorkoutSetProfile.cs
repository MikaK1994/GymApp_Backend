using API.Dtos;
using API.Models;
using AutoMapper;

namespace API.Profiles
{
    public class AppUserWorkoutSetProfile : Profile
    {
        public AppUserWorkoutSetProfile()
        {
            // tässä määritellään, mistä-> mihin mäppäys tehdään
            // eli pystymme nyt luomaan automapperin avulla automaattisesti
            // AppUserWorkout-tyyppisistä instansseista AppUserWorkoutDto-tyyppisiä instansseja
            CreateMap<AppUserWorkoutSet, AppUserWorkoutSetDto>();
        }
    }
}
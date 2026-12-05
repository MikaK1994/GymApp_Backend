using API.Dtos;
using API.Models;
using AutoMapper;

namespace API.Profiles
{
    public class AppUserProfile : Profile
    {
        public AppUserProfile()
        {
            // tässä määritellään, mistä-> mihin mäppäys tehdään
            // eli pystymme nyt luomaan automapperin avulla automaattisesti
            // AppUser-tyyppisistä instansseista AppUserDto-tyyppisiä instansseja
            CreateMap<AppUser, AppUserDto>();
        }
    }
}
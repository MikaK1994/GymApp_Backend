// API/Controllers/UsersController.cs
using API.CustomExceptions;
using API.Dtos;
using API.Interfaces;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

// lisää UsersController.cs:n alkuun: using AutoMapper;

// Voimme injektoida IMapper-tyyppisenä _mapperin mihin tahansa controlleriin
    public class UsersController(IAppUserService _userService, IMapper _mapper) : ControllerBase
    {

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AppUserDto>>> GetAll()
        {
            var users = await _userService.GetAll();

            return Ok(
                // Sitten käytämme Mapia näin. users-muuttuja sisältää kokoelman AppUser-modelluokan instansseja
                // se mäpätään AppUserDtohon
                _mapper.Map<IEnumerable<AppUserDto>>(users)
            );
        }
    }
}
using API.CustomExceptions;
using API.Dtos;
using API.Interfaces;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

// Voimme injektoida IMapper-tyyppisenä _mapperin mihin tahansa controlleriin
    public class AppUsersController(IAppUserService _userService, IMapper _mapper) : ControllerBase
    {
        [HttpGet]
        [Authorize(Policy = "RequireStaffRole")]
        public async Task<ActionResult<IEnumerable<AppUserDto>>> GetAll()
        {
            var users = await _userService.GetAll();

            return Ok(
                // Sitten käytämme Mapia näin. users-muuttuja sisältää kokoelman AppUser-modelluokan instansseja
                // se mäpätään AppUserDtohon
                _mapper.Map<IEnumerable<AppUserDto>>(users)
            );
        }

        [HttpPost("create")]
        public async Task<ActionResult<AppUserDto>> Create(CreateAppUserReq requestData)
        {
            try
            {
                var user = await _userService.Create(requestData);
                var userDto = _mapper.Map<AppUserDto>(user);
                return Ok(userDto);
            }

            catch (BusinessRuleException e)
            {
                // 409 Conflict: pyyntö oli kelvollinen, mutta käyttäjänimi on jo varattu
                return Conflict(new { title = "Error creating user", detail = e.Message });
            }

            catch (Exception)
            {
                // Tuntemattoman virheen viestiä ei palauteta asiakkaalle, koska se voi
                // paljastaa sisäisiä tietoja (esim. SQL-lauseita). Tästä lisää
                // luvussa Keskitetty virheiden käsittely.
                return Problem(
                    title: "Error creating user",
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }
        }

        [HttpPost("login")]
        public async Task<ActionResult<LoginRes>> Login(LoginReq requestData)
        {
            try
            {
                var token = await _userService.Login(requestData);

                return token;
            }
            catch (NotFoundException e)
            {
                // Sama vastaus sekä tuntemattomalle käyttäjälle että väärälle salasanalle,
                // jotta vastauksesta ei voi päätellä, mitkä käyttäjänimet ovat olemassa
                return NotFound(new { title = "user not found", detail = e.Message });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "RequireAdminRole")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                await _userService.Delete(id);

                // 204 No Content: onnistui, eikä palautettavaa ole
                return NoContent();
            }
            catch (NotFoundException e)
            {
                return NotFound(new { title = "user not found", detail = e.Message });
            }
        }

        [HttpGet("{id}")]
        [Authorize(Policy = "RequireStaffRole")]
        public async Task<ActionResult<AppUserDto>> GetById(int id)
        {
            var user = await _userService.GetById(id);
            var userDto = _mapper.Map<AppUserDto>(user);
            return Ok(userDto);
        }

        [HttpPut("{id}")]
        [Authorize(Policy = "RequireUserRole")]
        public async Task<ActionResult<AppUserDto>> Update(int id, CreateAppUserReq requestData)
        {
            try
            {
                var user = await _userService.Update(id, requestData);
                var userDto = _mapper.Map<AppUserDto>(user);
                return Ok(userDto);
            }
            catch (NotFoundException e)
            {
                return NotFound(new { title = "user not found", detail = e.Message });
            }
        }
        
        // PUT api/users/5/role
        [HttpPut("{id}/role")]
        [Authorize(Policy = "RequireAdminRole")]
        public async Task<ActionResult<AppUserDto>> SetRole(int id, SetRoleReq req)
        {
            try
            {
                var user = await _userService.SetRole(id, req.Role);

                return Ok(_mapper.Map<AppUserDto>(user));
            }
            catch (NotFoundException e)
            {
                return NotFound(new { title = "user not found", detail = e.Message });
            }
        }
    }
}
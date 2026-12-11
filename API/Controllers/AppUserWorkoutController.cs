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
    public class AppUserWorkoutController(IAppUserWorkoutService _workoutService, IMapper _mapper) : ControllerBase
    {
        [HttpGet]
        [Authorize(Policy = "RequireStaffRole")]
        public async Task<ActionResult<IEnumerable<AppUserWorkoutDto>>> GetAll()
        {
            var workouts = await _workoutService.GetAll();

            return Ok(
                // Sitten käytämme Mapia näin. workouts-muuttuja sisältää kokoelman AppUserWorkout-modelluokan instansseja
                // se mäpätään AppUserWorkoutDtohon
                _mapper.Map<IEnumerable<AppUserWorkoutDto>>(workouts)
            );
        }

        [HttpPost("create")]
        [Authorize(Policy = "RequireUserRole")]
        public async Task<ActionResult<AppUserWorkoutDto>> Create(CreateAppUserWorkoutReq requestData)
        {
            try
            {
                var workout = await _workoutService.Create(requestData);
                var workoutDto = _mapper.Map<AppUserWorkoutDto>(workout);
                return Ok(workoutDto);
            }

            catch (BusinessRuleException e)
            {
                // 409 Conflict: pyyntö oli kelvollinen, mutta nimi on jo varattu
                return Conflict(new { title = "Error creating workout", detail = e.Message });
            }

            catch (Exception)
            {
                // Tuntemattoman virheen viestiä ei palauteta asiakkaalle, koska se voi
                // paljastaa sisäisiä tietoja (esim. SQL-lauseita). Tästä lisää
                // luvussa Keskitetty virheiden käsittely.
                return Problem(
                    title: "Error creating workout",
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "RequireUserRole")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                await _workoutService.Delete(id);

                // 204 No Content: onnistui, eikä palautettavaa ole
                return NoContent();
            }
            catch (NotFoundException e)
            {
                return NotFound(new { title = "workout not found", detail = e.Message });
            }
            catch (BusinessRuleException e)
            {
                // 409 Conflict: pyyntö oli kelvollinen, mutta se on ristiriidassa
                // resurssin nykytilan kanssa
                return Conflict(new { title = "cannot delete workout", detail = e.Message });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Policy = "RequireUserRole")]
        public async Task<ActionResult<AppUserWorkoutDto>> Update(int id, CreateAppUserWorkoutReq requestData)
        {
            try
            {
                var workout = await _workoutService.Update(id, requestData);
                var workoutDto = _mapper.Map<AppUserWorkoutDto>(workout);
                return Ok(workoutDto);
            }
            catch (NotFoundException e)
            {
                return NotFound(new { title = "workout not found", detail = e.Message });
            }
            catch (BusinessRuleException e)
            {
                // 409 Conflict: pyyntö oli kelvollinen, mutta se on ristiriidassa
                // resurssin nykytilan kanssa
                return Conflict(new { title = "cannot update workout", detail = e.Message });
            }
        }

        [HttpGet("{id}")]
        [Authorize(Policy = "RequireStaffRole")]
        public async Task<ActionResult<AppUserWorkoutDto>> GetById(int id)
        {
            var workout = await _workoutService.GetById(id);
            var workoutDto = _mapper.Map<AppUserWorkoutDto>(workout);
            return Ok(workoutDto);
        }
    }
}
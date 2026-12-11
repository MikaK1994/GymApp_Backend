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
    public class AppUserWorkoutSetController(IAppUserWorkoutSetService _workoutSetService, IMapper _mapper) : ControllerBase
    {
        [HttpGet]
        [Authorize(Policy = "RequireStaffRole")]
        public async Task<ActionResult<IEnumerable<AppUserWorkoutSetDto>>> GetAll()
        {
            var workouts = await _workoutSetService.GetAll();

            return Ok(
                // Sitten käytämme Mapia näin. workouts-muuttuja sisältää kokoelman AppUserWorkout-modelluokan instansseja
                // se mäpätään AppUserWorkoutDtohon
                _mapper.Map<IEnumerable<AppUserWorkoutSetDto>>(workouts)
            );
        }

        [HttpPost("create")]
        [Authorize(Policy = "RequireUserRole")]
        public async Task<ActionResult<AppUserWorkoutSetDto>> Create(CreateAppUserWorkoutSetReq requestData)
        {
            try
            {
                var workoutSet = await _workoutSetService.Create(requestData);
                var workoutSetDto = _mapper.Map<AppUserWorkoutSetDto>(workoutSet);
                return Ok(workoutSetDto);
            }

            catch (WorkoutSetCreationException e)
            {
                // 409 Conflict: pyyntö oli kelvollinen, mutta käyttäjänimi on jo varattu
                return Conflict(new { title = "Error creating workout set", detail = e.Message });
            }

            catch (Exception)
            {
                // Tuntemattoman virheen viestiä ei palauteta asiakkaalle, koska se voi
                // paljastaa sisäisiä tietoja (esim. SQL-lauseita). Tästä lisää
                // luvussa Keskitetty virheiden käsittely.
                return Problem(
                    title: "Error creating workout set",
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }
        }

        [HttpPut("{id}")]
        [Authorize(Policy = "RequireUserRole")]
        public async Task<ActionResult<AppUserWorkoutSetDto>> Update(int id, CreateAppUserWorkoutSetReq requestData)
        {
            try
            {
                var workoutSet = await _workoutSetService.Update(id, requestData);
                var workoutSetDto = _mapper.Map<AppUserWorkoutSetDto>(workoutSet);
                return Ok(workoutSetDto);
            }
            catch (NotFoundException e)
            {
                return NotFound(new { title = "workout set not found", detail = e.Message });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "RequireUserRole")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                await _workoutSetService.Delete(id);

                // 204 No Content: onnistui, eikä palautettavaa ole
                return NoContent();
            }
            catch (NotFoundException e)
            {
                return NotFound(new { title = "workout set not found", detail = e.Message });
            }
        }

        [HttpGet("{id}")]
        [Authorize(Policy = "RequireStaffRole")]
        public async Task<ActionResult<AppUserWorkoutSetDto>> GetById(int id)
        {
            var workoutSet = await _workoutSetService.GetById(id);
            var workoutSetDto = _mapper.Map<AppUserWorkoutSetDto>(workoutSet);
            return Ok(workoutSetDto);
        }
    }
}
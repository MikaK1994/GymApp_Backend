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
    public class ExerciseController(IExerciseService _exerciseService, IMapper _mapper) : ControllerBase
    {
        [HttpGet]
        [Authorize(Policy = "RequireUserRole")]
        public async Task<ActionResult<IEnumerable<ExerciseDto>>> GetAll()
        {
            var exercises = await _exerciseService.GetAll();

            return Ok(
                // Sitten käytämme Mapia näin. exercises-muuttuja sisältää kokoelman Exercise-modelluokan instansseja
                // se mäpätään ExerciseDtohon
                _mapper.Map<IEnumerable<ExerciseDto>>(exercises)
            );
        }

        [HttpPost("create")]
        [Authorize(Policy = "RequireStaffRole")]
        public async Task<ActionResult<ExerciseDto>> Create(CreateExerciseReq requestData)
        {
            try
            {
                var exercise = await _exerciseService.Create(requestData);
                var exerciseDto = _mapper.Map<ExerciseDto>(exercise);
                return Ok(exerciseDto);
            }

            catch (BusinessRuleException e)
            {
                // 409 Conflict: pyyntö oli kelvollinen, mutta harjoituksen nimi on jo varattu
                return Conflict(new { title = "Error creating exercise", detail = e.Message });
            }

            catch (Exception)
            {
                // Tuntemattoman virheen viestiä ei palauteta asiakkaalle, koska se voi
                // paljastaa sisäisiä tietoja (esim. SQL-lauseita). Tästä lisää
                // luvussa Keskitetty virheiden käsittely.
                return Problem(
                    title: "Error creating exercise",
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "RequireAdminRole")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                await _exerciseService.Delete(id);

                // 204 No Content: onnistui, eikä palautettavaa ole
                return NoContent();
            }
            catch (NotFoundException e)
            {
                return NotFound(new { title = "exercise not found", detail = e.Message });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Policy = "RequireStaffRole")]
        public async Task<ActionResult<ExerciseDto>> Update(int id, CreateExerciseReq requestData)
        {
            try
            {
                var exercise = await _exerciseService.Update(id, requestData);
                var exerciseDto = _mapper.Map<ExerciseDto>(exercise);
                return Ok(exerciseDto);
            }
            catch (NotFoundException e)
            {
                return NotFound(new { title = "exercise not found", detail = e.Message });
            }
        }

        [HttpGet("{id}")]
        [Authorize(Policy = "RequireUserRole")]
        public async Task<ActionResult<ExerciseDto>> GetById(int id)
        {
            var exercise = await _exerciseService.GetById(id);
            var exerciseDto = _mapper.Map<ExerciseDto>(exercise);
            return Ok(exerciseDto);
        }
    }
}
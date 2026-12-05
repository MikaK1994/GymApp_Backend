using API.CustomExceptions;
using API.Data;
using API.Dtos;
using API.Interfaces;
using API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace API.Services
{
    // DataContext injektoidaan konstruktorissa.
    // Se toimii repositoriona, joten erillistä repository-luokkaa ei tarvita.
    public class ExerciseService(DataContext _repository) : IExerciseService
    {
        public async Task<IEnumerable<Exercise>> GetAll()
        {
            // EF Core luo tästä kyselyn: SELECT * FROM Exercises
            return await _repository.Exercises.ToListAsync();
        }

        public async Task<Exercise> GetById(int id)
        {
            // FirstOrDefaultAsync palauttaa null, jos riviä ei löydy.
            // FirstAsync heittäisi poikkeuksen.
            var exercise = await _repository.Exercises.FirstOrDefaultAsync(e => e.Id == id);

            if (exercise == null)
            {
                throw new NotFoundException($"Exercise {id} not found");
            }

            return exercise;
        }

        public async Task<Exercise> Create(CreateExerciseReq requestData)
        {
            var existingExercise = await GetByExerciseName(requestData.Exercisename);
            if (existingExercise != null)
            {
                throw new ExerciseCreationException("Exercise name must be unique.");
            }

            var exercise = new Exercise { ExerciseName = requestData.Exercisename, MuscleGroup = requestData.Musclegroup };

            await _repository.Exercises.AddAsync(exercise);
            await _repository.SaveChangesAsync();

            return exercise;
        }

        public async Task<Exercise> Update(int id, CreateExerciseReq requestData)
        {
            var exercise = await GetById(id);

            exercise.ExerciseName = requestData.Exercisename;
            exercise.MuscleGroup = requestData.Musclegroup;

            // Huomaa: muokattaessa ei tarvita AddAsyncia.
            // EF Core seuraa hakemaansa oliota ja huomaa muutoksen itse.
            await _repository.SaveChangesAsync();

            return exercise;
        }

        public async Task Delete(int id)
        {
            var exercise = await GetById(id);

            _repository.Exercises.Remove(exercise);
            await _repository.SaveChangesAsync();
        }
        public async Task<Exercise?> GetByExerciseName(string exercisename)
            {
            // FirstOrDefaultAsync palauttaa null, jos hakuehdolla ei löydy yhtään riviä tietokannasta
            // muuten sen rivin tiedot, joka niillä löytyy
            // FirstAsync puolestaan heittää poikkeuksen, jos hakuehdolla ei löydy osumia tietokannasta
            // EF Core luo tästä sql-kyselyn SELECT * FROM Exercises WHERE LOWER(ExerciseName) = ? LIMIT 1;
            // jossa kysymysmerkin paikalle tulee exercisename-muuttujan arvo

            var exercise = await _repository.Exercises.FirstOrDefaultAsync(e => e.ExerciseName.ToLower() == exercisename.ToLower());
            return exercise;
        }
    }
}
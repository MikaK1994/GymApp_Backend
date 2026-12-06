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
    public class AppUserWorkoutService(DataContext _repository) : IAppUserWorkoutService
    {
        public async Task<IEnumerable<AppUserWorkout>> GetAll()
        {
            // EF Core luo tästä kyselyn: SELECT * FROM Users
            return await _repository.AppUserWorkouts.ToListAsync();
        }

        public async Task<AppUserWorkout> GetById(int id)
        {
            // FirstOrDefaultAsync palauttaa null, jos riviä ei löydy.
            // FirstAsync heittäisi poikkeuksen.
            var appUserWorkout = await _repository.AppUserWorkouts.FirstOrDefaultAsync(u => u.Id == id);

            if (appUserWorkout == null)
            {
                throw new NotFoundException($"Workout {id} not found");
            }

            return appUserWorkout;
        }

        public async Task<AppUserWorkout> Create(CreateAppUserWorkoutReq requestData)
        {
            await EnsureNameIsFree(requestData.Name, requestData.AppUserId);

            var existingWorkout = await GetByWorkoutName(requestData.Name, requestData.AppUserId);
            if (existingWorkout != null)
            {
                throw new WorkoutCreationException("Workout name already in use.");
            }

            var appUserWorkout = new AppUserWorkout { Name = requestData.Name, Description = requestData.Description, 
            AppUserId = requestData.AppUserId };

            // EF Coressa rivi lisätään ensin muutoslistaan
            await _repository.AppUserWorkouts.AddAsync(appUserWorkout);
            // ja tallennetaan vasta SaveChangesAsyncissa
            await _repository.SaveChangesAsync();

            return appUserWorkout;
        }

        public async Task<AppUserWorkout> Update(int id, CreateAppUserWorkoutReq requestData)
        {
            var appUserWorkout = await GetById(id);

            await EnsureNameIsFree(requestData.Name, id);

            appUserWorkout.Name = requestData.Name;
            appUserWorkout.Description = requestData.Description;
            appUserWorkout.AppUserId = requestData.AppUserId;

            // Huomaa: muokattaessa ei tarvita AddAsyncia.
            // EF Core seuraa hakemaansa oliota ja huomaa muutoksen itse.
            await _repository.SaveChangesAsync();

            return appUserWorkout;
        }

        public async Task Delete(int id)
        {
            var appUserWorkout = await GetById(id);

            var hasWorkoutSets = await _repository.AppUserWorkoutSets.AnyAsync(w => w.AppUserWorkoutId == id);

            if (hasWorkoutSets)
            {
                throw new BusinessRuleException("Cannot delete workout while it has workout sets.");
            }

            _repository.AppUserWorkouts.Remove(appUserWorkout);
            await _repository.SaveChangesAsync();
        }
        public async Task<AppUserWorkout?> GetByWorkoutName(string workoutname, int appUserId)
        {
            // FirstOrDefaultAsync palauttaa null, jos hakuehdolla ei löydy yhtään riviä tietokannasta
            // muuten sen rivin tiedot, joka niillä löytyy
            // FirstAsync puolestaan heittää poikkeuksen, jos hakuehdolla ei löydy osumia tietokannasta
            // EF Core luo tästä sql-kyselyn SELECT * FROM AppUserWorkouts WHERE LOWER(Name) = ? AND AppUserId = ? LIMIT 1;
            // jossa kysymysmerkkien paikalle tulee workoutname-muuttujan ja appUserId-muuttujan arvot

            var appUserWorkout = await _repository.AppUserWorkouts.FirstOrDefaultAsync(w => 
            w.Name.ToLower() == workoutname.ToLower() && w.AppUserId == appUserId);

            return appUserWorkout;
        }

        // Sama tarkistus tarvitaan kahdessa metodissa, joten se on omassa metodissaan
        private async Task EnsureNameIsFree(string name, int? exceptId = null)
        {
            var taken = await _repository.AppUserWorkouts
            .AnyAsync(w => w.Name == name && w.Id != exceptId);

            if (taken)
            {
                throw new BusinessRuleException($"Workout {name} already exists");
            }
        }
    }
}
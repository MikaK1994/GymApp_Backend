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
    public class AppUserWorkoutSetService(DataContext _repository) : IAppUserWorkoutSetService
    {
        public async Task<IEnumerable<AppUserWorkoutSet>> GetAll()
        {
            // EF Core luo tästä kyselyn: SELECT * FROM UserWorkoutSets
            return await _repository.AppUserWorkoutSets.ToListAsync();
        }

        public async Task<AppUserWorkoutSet> GetById(int id)
        {
            // FirstOrDefaultAsync palauttaa null, jos riviä ei löydy.
            // FirstAsync heittäisi poikkeuksen.
            var appUserWorkoutSet = await _repository.AppUserWorkoutSets.FirstOrDefaultAsync(u => u.Id == id);

            if (appUserWorkoutSet == null)
            {
                throw new NotFoundException($"Workout set {id} not found");
            }

            return appUserWorkoutSet;
        }

        public async Task<AppUserWorkoutSet> Create(CreateAppUserWorkoutSetReq requestData)
        {
            var appUserWorkoutSet = new AppUserWorkoutSet
            {
                Sets = requestData.Sets,
                Reps = requestData.Reps,
                AppUserWorkoutId = requestData.AppUserWorkoutId,
                ExerciseId = requestData.ExerciseId
            };

            // EF Coressa rivi lisätään ensin muutoslistaan
            await _repository.AppUserWorkoutSets.AddAsync(appUserWorkoutSet);
            // ja tallennetaan vasta SaveChangesAsyncissa
            await _repository.SaveChangesAsync();

            return appUserWorkoutSet;
        }

        public async Task<AppUserWorkoutSet> Update(int id, CreateAppUserWorkoutSetReq requestData)
        {
            var appUserWorkoutSet = await GetById(id);

            appUserWorkoutSet.Sets = requestData.Sets;
            appUserWorkoutSet.Reps = requestData.Reps;
            appUserWorkoutSet.AppUserWorkoutId = requestData.AppUserWorkoutId;
            appUserWorkoutSet.ExerciseId = requestData.ExerciseId;

            // Huomaa: muokattaessa ei tarvita AddAsyncia.
            // EF Core seuraa hakemaansa oliota ja huomaa muutoksen itse.
            await _repository.SaveChangesAsync();

            return appUserWorkoutSet;
        }

        public async Task Delete(int id)
        {
            var appUserWorkoutSet = await GetById(id);

            _repository.AppUserWorkoutSets.Remove(appUserWorkoutSet);
            await _repository.SaveChangesAsync();
        }
        public async Task<AppUserWorkoutSet?> GetByWorkoutSetDetails(int sets, int reps, int appUserWorkoutId, int exerciseId)
        {
            // FirstOrDefaultAsync palauttaa null, jos hakuehdolla ei löydy yhtään riviä tietokannasta
            // muuten sen rivin tiedot, joka niillä löytyy
            // FirstAsync puolestaan heittää poikkeuksen, jos hakuehdolla ei löydy osumia tietokannasta
            // EF Core luo tästä sql-kyselyn SELECT * FROM AppUserWorkoutSets WHERE Sets = ? AND Reps = ? AND AppUserWorkoutId = ? AND ExerciseId = ? LIMIT 1;
            // jossa kysymysmerkkien paikalle tulee sets-, reps-, appUserWorkoutId- ja exerciseId-muuttujan arvot

            var appUserWorkoutSet = await _repository.AppUserWorkoutSets.FirstOrDefaultAsync(w => 
            w.Sets == sets && w.Reps == reps && w.AppUserWorkoutId == appUserWorkoutId && w.ExerciseId == exerciseId);

            return appUserWorkoutSet;
        }
    }
}
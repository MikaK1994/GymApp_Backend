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
    public class AppUserService(DataContext _repository, IPasswordHasher<AppUser> passwordHasher) : IAppUserService
    {
        public async Task<IEnumerable<AppUser>> GetAll()
        {
            // EF Core luo tästä kyselyn: SELECT * FROM Users
            return await _repository.Users.ToListAsync();
        }

        public async Task<AppUser> GetById(int id)
        {
            // FirstOrDefaultAsync palauttaa null, jos riviä ei löydy.
            // FirstAsync heittäisi poikkeuksen.
            var appUser = await _repository.Users.FirstOrDefaultAsync(u => u.Id == id);

            if (appUser == null)
            {
                throw new NotFoundException($"AppUser {id} not found");
            }

            return appUser;
        }

        public async Task<AppUser> Create(CreateAppUserReq requestData)
        {
            await EnsureUsernameIsFree(requestData.Username);

            var existingUser = await GetByUserName(requestData.Username);
            if (existingUser != null)
            {
                throw new UserRegistrationException($"Username must be unique.");
            }

            var appUser = new AppUser { Username = requestData.Username, Email = requestData.Email, 
            Role = "user", HashedPassword = "" };

            appUser.HashedPassword = passwordHasher.HashPassword(appUser, requestData.Password);

            // EF Coressa rivi lisätään ensin muutoslistaan
            await _repository.Users.AddAsync(appUser);
            // ja tallennetaan vasta SaveChangesAsyncissa
            await _repository.SaveChangesAsync();

            return appUser;
        }

        public async Task<AppUser> Update(int id, CreateAppUserReq requestData)
        {
            var appUser = await GetById(id);

            await EnsureUsernameIsFree(requestData.Username);

            appUser.Username = requestData.Username;
            appUser.Email = requestData.Email;

            // Huomaa: muokattaessa ei tarvita AddAsyncia.
            // EF Core seuraa hakemaansa oliota ja huomaa muutoksen itse.
            await _repository.SaveChangesAsync();

            return appUser;
        }

        public async Task Delete(int id)
        {
            var appUser = await GetById(id);

            var hasWorkouts = await _repository.AppUserWorkouts.AnyAsync(u => u.AppUserId == id);

            if (hasWorkouts)
            {
                throw new BusinessRuleException("Cannot delete user while they have workouts.");
            }

            _repository.Users.Remove(appUser);
            await _repository.SaveChangesAsync();
        }
        public async Task<AppUser?> GetByUserName(string username)
        {
            // FirstOrDefaultAsync palauttaa null, jos hakuehdolla ei löydy yhtään riviä tietokannasta
            // muuten sen rivin tiedot, joka niillä löytyy
            // FirstAsync puolestaan heittää poikkeuksen, jos hakuehdolla ei löydy osumia tietokannasta
            // EF Core luo tästä sql-kyselyn SELECT * FROM Users WHERE LOWER(UserName) = ? LIMIT 1;
            // jossa kysymysmerkin paikalle tulee username-muuttujan arvo

            var user = await _repository.Users.FirstOrDefaultAsync(u => u.Username.ToLower() == username.ToLower());
            return user;
        }

        private async Task EnsureUsernameIsFree(string username)
        {
            var taken = await _repository.Users
            .AnyAsync(u => u.Username == username);

            if (taken)
                {
                    throw new BusinessRuleException($"Username {username} already exists");
                }
        }
    }
}
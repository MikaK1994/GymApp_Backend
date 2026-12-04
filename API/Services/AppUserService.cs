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

            appUser.Username = requestData.Username;
            appUser.Email = requestData.Email;
            appUser.Role = requestData.Role;

            // Huomaa: muokattaessa ei tarvita AddAsyncia.
            // EF Core seuraa hakemaansa oliota ja huomaa muutoksen itse.
            await _repository.SaveChangesAsync();

            return appUser;
        }

        public async Task Delete(int id)
        {
            var appUser = await GetById(id);

            _repository.Users.Remove(appUser);
            await _repository.SaveChangesAsync();
        }
    }
}
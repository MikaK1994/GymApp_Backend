using API.Dtos;
using API.Models;

namespace API.Interfaces
{
    public interface ICategoryService
    {
        Task<IEnumerable<AppUser>> GetAll();
        Task<AppUser> GetById(int id);
        Task<AppUser> Create(CreateAppUserReq requestData);
        Task<AppUser> Update(int id, CreateAppUserReq requestData);
        Task Delete(int id);
    }
}
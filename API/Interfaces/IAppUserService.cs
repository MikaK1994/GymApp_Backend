using API.Dtos;
using API.Models;

namespace API.Interfaces
{
    public interface IAppUserService
    {
        Task<IEnumerable<AppUser>> GetAll();
        Task<AppUser> GetById(int id);
        Task<AppUser> Create(CreateAppUserReq requestData);
        Task<AppUser> Update(int id, CreateAppUserReq requestData);
        Task Delete(int id);
        Task<AppUser?> GetByUserName(string username);
        Task<LoginRes> Login(LoginReq requestData);
        Task<AppUser> SetRole(int userId, string role);
    }
}
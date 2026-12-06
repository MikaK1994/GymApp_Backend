using API.Dtos;
using API.Models;

namespace API.Interfaces
{
    public interface IAppUserWorkoutSetService
    {
        Task<IEnumerable<AppUserWorkoutSet>> GetAll();
        Task<AppUserWorkoutSet> GetById(int id);
        Task<AppUserWorkoutSet> Create(CreateAppUserWorkoutSetReq requestData);
        Task<AppUserWorkoutSet> Update(int id, CreateAppUserWorkoutSetReq requestData);
        Task Delete(int id);
    }
}
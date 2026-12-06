using API.Dtos;
using API.Models;

namespace API.Interfaces
{
    public interface IAppUserWorkoutService
    {
        Task<IEnumerable<AppUserWorkout>> GetAll();
        Task<AppUserWorkout> GetById(int id);
        Task<AppUserWorkout> Create(CreateAppUserWorkoutReq requestData);
        Task<AppUserWorkout> Update(int id, CreateAppUserWorkoutReq requestData);
        Task Delete(int id);
        Task<AppUserWorkout?> GetByWorkoutName(string workoutName, int appUserId);
    }
}
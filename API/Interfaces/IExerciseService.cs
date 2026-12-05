using API.Dtos;
using API.Models;

namespace API.Interfaces
{
    public interface IExerciseService
    {
        Task<IEnumerable<Exercise>> GetAll();
        Task<Exercise> GetById(int id);
        Task<Exercise> Create(CreateExerciseReq requestData);
        Task<Exercise> Update(int id, CreateExerciseReq requestData);
        Task Delete(int id);
        Task<Exercise?> GetByExerciseName(string exercisename);
    }
}
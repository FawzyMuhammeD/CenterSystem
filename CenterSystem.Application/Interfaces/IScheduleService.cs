using CenterSystem.Application.DTOs;

namespace CenterSystem.Application.Interfaces
{
    public interface IScheduleService
    {
        Task <IEnumerable<ScheduleDTO>> GetAllSchedulesAsync();
        Task<UpdateScheduleDTO> GetScheduleByIdAsync(int id);
        Task CreateScheduleAsync(CreateScheduleDTO CreteScheduleDTO);
        Task UpdateSchedulesAsync(UpdateScheduleDTO UbdateScheduleDTO);
        Task DeleteSchedulesAsync(int id);
    }
}

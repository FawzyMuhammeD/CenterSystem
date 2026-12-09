using CenterSystem.Application.DTOs;
using CenterSystem.Application.Interfaces;
using CenterSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CenterSystem.Application.Services
{
    public class ScheduleService : IScheduleService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ScheduleService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }


        public async Task<IEnumerable<ScheduleDTO>> GetAllSchedulesAsync()
        {
            return await _unitOfWork.Schedules
                   .GetQueryable()
                   .Select(s => new ScheduleDTO
                   {
                       Id = s.Id,
                       GroupId = s.GroupId,
                       GroupName = s.Group!.Name,
                       Day = s.Day,
                       Time = s.Time,
                   })
                   .ToListAsync();
        }

        public async Task<UpdateScheduleDTO> GetScheduleByIdAsync(int id)
        {
            var schedule = await _unitOfWork.Schedules
                .GetByIdAsync(id);

            if (schedule is null)
                throw new KeyNotFoundException("Schedule Not Found");

            return new UpdateScheduleDTO
            {
                Id = schedule.Id,
                GroupId = schedule.GroupId,
                GroupName = schedule.Group?.Name ?? string.Empty,
                Day = schedule.Day,
                Time = schedule.Time,
            };
        }


        public async Task CreateScheduleAsync(CreateScheduleDTO CreateScheduleDTO)
        {
            var group = await _unitOfWork.Groups
                 .GetByIdAsync(CreateScheduleDTO.GroupId);

            if (group is null)
                throw new KeyNotFoundException("Group Not Found");

            var exists = await _unitOfWork.Schedules
                .GetQueryable()
                .AnyAsync(s =>
                s.GroupId == CreateScheduleDTO.GroupId &&
                s.Day == CreateScheduleDTO.Day &&
                s.Time == CreateScheduleDTO.Time);

            if (exists)
                throw new InvalidOperationException("Alrady Exist");

            var schedule = new Schedule
            {
                GroupId = CreateScheduleDTO.GroupId,
                GroupeName = group.Name,
                Day = CreateScheduleDTO.Day,
                Time = CreateScheduleDTO.Time
            };

            await _unitOfWork.Schedules.AddAsync(schedule);
            await _unitOfWork.CompleteAsync();
        }


        public async Task UpdateSchedulesAsync(UpdateScheduleDTO updateScheduleDTO)
        {
            // 1
            var schedule = await _unitOfWork.Schedules
                .GetByIdAsync(updateScheduleDTO.Id);

            if (schedule is null)
                throw new KeyNotFoundException("Schedule Not Found");

            // 2
            var group = await _unitOfWork.Groups
                .GetByIdAsync(updateScheduleDTO.GroupId);
            if (group is null)
            {
                throw new KeyNotFoundException("Group Not Found");
            }

            // 3
            var exist = await _unitOfWork.Schedules
                .GetQueryable()
                .AnyAsync(s => 
                s.Id == updateScheduleDTO.Id &&
                s.GroupId == updateScheduleDTO.GroupId &&
                s.Day == updateScheduleDTO.Day &&
                s.Time == updateScheduleDTO.Time);

            if (exist)
                throw new InvalidOperationException("Alrady Exist");

            // 4
            schedule.GroupId = updateScheduleDTO.GroupId;
            schedule.GroupeName = group.Name;
            schedule.Day = updateScheduleDTO.Day;
            schedule.Time = updateScheduleDTO.Time;
            
            // 5
            _unitOfWork.Schedules.Update(schedule);
            await _unitOfWork.CompleteAsync();

        }

        public async Task DeleteSchedulesAsync(int id)
        {
            var schedule = await _unitOfWork.Schedules
                .GetByIdAsync(id);
            if (schedule is null)
                throw new KeyNotFoundException("Not Found");

            _unitOfWork.Schedules.Delete(schedule);
            await _unitOfWork.CompleteAsync();
        }


        #region GetById
        ///public async Task<ScheduleDTO?> GetScheduleByIdAsync(int id)
        ///{
        ///    var schedule = await _unitOfWork.Schedules.GetByIdAsync(id);
        ///    if (schedule == null) return null;
        ///    return new ScheduleDTO
        ///    {
        ///        GroupId = schedule.GroupId,
        ///        GroupName = schedule.Group != null ? schedule.Group.Name : null,
        ///        Day = schedule.Day,
        ///        Time = schedule.Time,
        ///    };
        ///} 
        #endregion
    }
}

using CenterSystem.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CenterSystem.Application.Interfaces
{
    public interface ITeacherService
    {
        Task<List<TeacherDTO>> GetAllAsync();
        Task<TeacherDTO> GetByIdAsync(int id);

        Task AddAsync(TeacherDTO dto);
        Task UpdateAsync(TeacherDTO dto);
        Task DeleteAsync(int id);
    }
}

using CenterSystem.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CenterSystem.Application.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardDTO> GetDataAsync();
    }
}

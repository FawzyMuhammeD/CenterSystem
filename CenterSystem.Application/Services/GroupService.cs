using CenterSystem.Application.DTOs;
using CenterSystem.Application.Interfaces;
using CenterSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CenterSystem.Application.Services
{
    public class GroupService : IGroupService
    {
        private readonly IUnitOfWork _unitOfWork;

        public GroupService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;   
        }

        ///public async Task<IEnumerable<GroupDTO>> GetAllAsync()
        ///{
        ///    return await _unitOfWork.Groups.GetQueryable()
        ///        .Select(g => new GroupDTO
        ///        {
        ///            Id = g.Id,
        ///        }).ToListAsync();
        ///}
        
        public async Task<IEnumerable<GroupDTO>> GetAllAsync()
        {
            var groups = await _unitOfWork.Groups.GetQueryable()
                .Include(g => g.Teacher)
                .Include(g => g.Subject)
                .ToListAsync();

            return groups.Select(g => MapToDTO(g));
        }

        public async Task<GroupDTO> GetByIdAsync(int id)
        {
            var group = await _unitOfWork.Groups.GetQueryable()
                .Include(g => g.Teacher)
                .Include(g => g.Subject)
                .FirstOrDefaultAsync(g => g.Id == id);

            if (group == null) return null;

            return MapToDTO(group);
        }

        public async Task<PagedResult<GroupDTO>> GetPagedAsync(string search, int pageNumber, int pageSize)
        {
            var query = _unitOfWork.Groups.GetQueryable()
                .Include(g => g.Teacher)
                .Include(g => g.Subject)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(g => g.Name.Contains(search) || g.Teacher.Name.Contains(search) || g.Subject.Name.Contains(search));
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(g => g.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(g => MapToDTO(g))
                .ToListAsync();

            return new PagedResult<GroupDTO>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task AddAsync(GroupDTO dto)
        {
            var group = new Group
            {
                Name = dto.Name,
                TeacherId = dto.TeacherId,
                SubjectId = dto.SubjectId,
                Price = dto.Price,
                MaxStudents = dto.MaxStudents,
                PricePerSession = dto.PricePerSession,
                MonthlyFee = dto.MonthlyFee,
                BillingType = dto.BillingType
            };

            await _unitOfWork.Groups.AddAsync(group);
            await _unitOfWork.CompleteAsync();
        }

        public async Task UpdateAsync(GroupDTO dto)
        {
            var group = await _unitOfWork.Groups.GetByIdAsync(dto.Id);

            if (group == null)
                throw new Exception("Group not found");

            group.Name = dto.Name;
            group.TeacherId = dto.TeacherId;
            group.SubjectId = dto.SubjectId;
            group.Price = dto.Price;
            group.MaxStudents = dto.MaxStudents;
            group.PricePerSession = dto.PricePerSession;
            group.MonthlyFee = dto.MonthlyFee;
            group.BillingType = dto.BillingType;

            _unitOfWork.Groups.Update(group);
            await _unitOfWork.CompleteAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var group = await _unitOfWork.Groups.GetByIdAsync(id);

            if (group == null)
                throw new Exception("Group not found");

            _unitOfWork.Groups.Delete(group);
            await _unitOfWork.CompleteAsync();
        }

        private static GroupDTO MapToDTO(Group g)
        {
            return new GroupDTO
            {
                Id = g.Id,
                Name = g.Name,
                TeacherId = g.TeacherId,
                TeacherName = g.Teacher?.Name,
                SubjectId = g.SubjectId,
                SubjectName = g.Subject?.Name,
                Price = g.Price,
                MaxStudents = g.MaxStudents,
                PricePerSession = g.PricePerSession,
                MonthlyFee = g.MonthlyFee,
                BillingType = g.BillingType
            };
        }

    }
}

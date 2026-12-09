using CenterSystem.Application.DTOs;
using CenterSystem.Application.Interfaces;
using CenterSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

// Done
namespace CenterSystem.Application.Services
{
    public class SubjectService : ISubjectService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SubjectService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<SubjectDTO>> GetAllAsync()
        {
            return await _unitOfWork.Subjects
                .GetQueryable()
                .AsNoTracking()
                .Select(s => new SubjectDTO
                {
                    Id = s.Id,
                    Name = s.Name,
                })
              .ToListAsync();

        }

        public async Task<SubjectDTO> GetByIdAsync(int id)
        {
            var subject = await _unitOfWork.Subjects
                .GetByIdAsync(id);

            if (subject is null)
                throw new ArgumentNullException("No Subject Found");

            return new SubjectDTO
            {
                Id = subject.Id,
                Name = subject.Name
            };
        }

        public async Task<PagedResult<SubjectDTO>> GetPagedAsync(string search, int pageNumber, int pageSize)
        {
            var query = _unitOfWork.Subjects.GetQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(s => s.Name.Contains(search));
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(s => s.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(s => new SubjectDTO
                {
                    Id = s.Id,
                    Name = s.Name
                })
                .ToListAsync();

            return new PagedResult<SubjectDTO>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task AddAsync(SubjectDTO dto)
        {
            var exist = await _unitOfWork.Subjects
                .GetQueryable()
                .AnyAsync(s => s.Name == dto.Name);

            if (exist)
                throw new Exception("Already Exist");

            var subject = new Subject
            {
                Name = dto.Name,
                Teachers = new List<Teacher>(),
                Groups = new List<Group>()
            };

            await _unitOfWork.Subjects.AddAsync(subject);

            await _unitOfWork.CompleteAsync();
        }

        public async Task UpdateAsync(SubjectDTO dto)
        {
            var subject = await _unitOfWork.Subjects.GetByIdAsync(dto.Id);

            if (subject == null)
                throw new Exception("Subject not found");

            subject.Name = dto.Name;

            _unitOfWork.Subjects.Update(subject);
            await _unitOfWork.CompleteAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var subject = await _unitOfWork.Subjects
                .GetByIdAsync(id);

            if (subject == null)
                throw new Exception("Subject not found");

            _unitOfWork.Subjects.Delete(subject);
            await _unitOfWork.CompleteAsync();
        }
    }
}


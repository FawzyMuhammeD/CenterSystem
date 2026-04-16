using CenterSystem.Application.DTOs;
using CenterSystem.Application.Interfaces;
using CenterSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

public class StudentService : IStudentService
{
    private readonly IUnitOfWork _unitOfWork;

    public StudentService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }


    public async Task<IEnumerable<StudentDTO>> GetAllAsync()
    {
        return await _unitOfWork.Students
            .GetQueryable().Select(s => new StudentDTO
            {
                Id = s.Id,
                Name = s.Name,
                Phone = s.Phone,
                ParentPhone = s.ParentPhone,
                Grade = s.Grade
            }).ToListAsync();




    }



    //public async Task<IEnumerable<StudentDTO>> GetAllAsync()
    //{
    //    var students = await _unitOfWork.Students.GetAllAsync();

    //    return students.Select(s => new StudentDTO
    //    {
    //        Id = s.Id,
    //        Name = s.Name,
    //        Phone = s.Phone,
    //        ParentPhone = s.ParentPhone,
    //        Grade = s.Grade
    //    });
    //}

    public async Task<StudentDTO> GetByIdAsync(int id)
    {
        var student = await _unitOfWork.Students.GetByIdAsync(id);

        if (student == null) return null;

        return new StudentDTO
        {
            Id = student.Id,
            Name = student.Name,
            Phone = student.Phone,
            ParentPhone = student.ParentPhone,
            Grade = student.Grade
        };
    }

    public async Task<PagedResult<StudentDTO>> GetPagedAsync(string search, int pageNumber, int pageSize)
    {
        var query = _unitOfWork.Students.GetQueryable();

        // Serach 
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(s =>
            s.Name.Contains(search) ||
            s.Phone.Contains(search));
        }

        // Total Count
        var totalcount = await query.CountAsync();

        // Pagination
        var students = await query
            .OrderBy(s => s.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(s => new StudentDTO
            {
                Id = s.Id,
                Name = s.Name,
                Phone = s.Phone,
                ParentPhone = s.ParentPhone,
                Grade = s.Grade
            })
            .ToListAsync();

        return new PagedResult<StudentDTO>
        {
            Items = students,
            TotalCount = totalcount,
            PageNumber = pageNumber,
            PageSize = pageSize
        };

    }

    public async Task AddAsync(StudentDTO dto)
    {
        var student = new Student
        {
            Name = dto.Name,
            Phone = dto.Phone,
            ParentPhone = dto.ParentPhone,
            Grade = dto.Grade
        };

        await _unitOfWork.Students.AddAsync(student);
        await _unitOfWork.CompleteAsync();
    }

    public async Task UpdateAsync(StudentDTO dto)
    {
        var student = await _unitOfWork.Students.GetByIdAsync(dto.Id);

        if (student == null)
            throw new Exception("Student not found");

        student.Name = dto.Name;
        student.Phone = dto.Phone;
        student.ParentPhone = dto.ParentPhone;
        student.Grade = dto.Grade;

        _unitOfWork.Students.Update(student);
        await _unitOfWork.CompleteAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var student = await _unitOfWork.Students.GetByIdAsync(id);

        if (student == null)
            throw new Exception("Student not found");

        _unitOfWork.Students.Delete(student);
        await _unitOfWork.CompleteAsync();
    }





}
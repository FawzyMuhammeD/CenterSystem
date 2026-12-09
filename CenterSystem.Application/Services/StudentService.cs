using CenterSystem.Application.DTOs;
using CenterSystem.Application.Interfaces;
using CenterSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

// Done
public class StudentService : IStudentService
{
    private readonly IUnitOfWork _unitOfWork;

    public StudentService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    public async Task<IEnumerable<StudentDTO>> GetAllStudentAsync()
    {
        return await _unitOfWork.Students
            .GetQueryable()
            .Select(s => new StudentDTO
            {
                Id = s.Id,
                Name = s.Name,
                Phone = s.Phone,
                ParentPhone = s.ParentPhone,
                Grade = s.Grade
            }).AsNoTracking().ToListAsync();
    }

    public async Task<StudentDTO?> GetStudentByIdAsync(int id)
    {
        var student = await _unitOfWork.Students
            .GetByIdAsync(id);
        if (student is null)
            throw new ArgumentNullException("Not found student");

        return new StudentDTO
        {
            Id = student.Id,
            Name = student.Name,
            Phone = student.Phone,
            ParentPhone = student.ParentPhone,
            Grade = student.Grade
        };

        #region Old
        //return await _unitOfWork.Students
        //    .GetQueryable()
        //    .Where(s => s.Id == id)
        //    .Select(s => new StudentDTO
        //    {
        //        Id = s.Id,
        //        Name = s.Name,
        //        Phone = s.Phone,
        //        ParentPhone = s.ParentPhone,
        //        Grade = s.Grade

        //    })
        //    .FirstOrDefaultAsync(); 
        #endregion
    }

    public async Task CreateStudentAsync(CreateStudentDTO dto)
    {
            
        var exist = await _unitOfWork.Students
            .GetQueryable()
            .AnyAsync(s => s.Phone == dto.Phone);
        if (exist)
        
            throw new Exception("Student Already Exist With This Phone Number");
        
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

    public async Task DeleteStudentByIdAsync(int id)
    {
        var student = await _unitOfWork.Students
            .GetByIdAsync(id);

        if (student is null)
            throw new KeyNotFoundException("Student not found");

        _unitOfWork.Students.Delete(student);
        await _unitOfWork.CompleteAsync();
    }

    public async Task UpdateStudentAsync(UpdateStudentDTO dto)
    {
        var student = await _unitOfWork.Students
            .GetByIdAsync(dto.Id);

            if (student is null)
            throw new InvalidOperationException("Student Not Found");

        student.Name = dto.Name;
        student.Phone = dto.Phone;
        student.ParentPhone = dto.ParentPhone;
        student.Grade = dto.Grade;

        _unitOfWork.Students.Update(student);
        await _unitOfWork.CompleteAsync();

        ///var exist = await _unitOfWork.Students
        ///.GetQueryable()
        ///.AnyAsync(s =>
        ///s.Id == dto.Id &&
        ///s.Phone == dto.Phone &&
        ///s.ParentPhone == dto.ParentPhone &&
        ///s.Grade == dto.Grade 
        ///);
        ///if (exist)
        ///    throw new KeyNotFoundException("Student Already Exist");
    }


    #region GetPagedAsyncMethod
    public async Task<PagedResult<StudentDTO>> GetPagedAsync(string search, int pageNumber, int pageSize)
    {
        var query = _unitOfWork.Students.GetQueryable();

        // Search 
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
            .AsNoTracking()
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
    #endregion

    #region GetStudentCountByGradeAsyncMethod
    public async Task<Dictionary<string, int>> GetStudentCountByGradeAsync()
    {
        return await _unitOfWork.Students.GetQueryable()
            .GroupBy(s => s.Grade)
            .Select(g => new
            {
                Grade = g.Key,
                Count = g.Count()
            })
            .ToDictionaryAsync(x => x.Grade, x => x.Count);
    }
    #endregion

    //public async Task CreateStudentAsync(StudentDTO dto)
    //{
    //   // var student = new Student
    //   // {
    //   //     Name = dto.Name,
    //   //     Phone = dto.Phone,
    //   //     ParentPhone = dto.ParentPhone,
    //   //     Grade = dto.Grade
    //   // };

    //   //await _unitOfWork.Students.AddAsync(student);
    //   // await _unitOfWork.CompleteAsync();
    //}


    //public async Task UpdateAsync(StudentDTO dto)
    //{
    //    var student = await _unitOfWork.Students.GetByIdAsync(dto.Id);

    //    if (student == null)
    //        throw new Exception("Student not found");

    //    student.Name = dto.Name;
    //    student.Phone = dto.Phone;
    //    student.ParentPhone = dto.ParentPhone;
    //    student.Grade = dto.Grade;

    //    _unitOfWork.Students.Delete(student);
    //    await _unitOfWork.CompleteAsync();
    //}

    //public async Task DeleteAsync(int id)
    //{
    //    var student = await _unitOfWork.Students.GetByIdAsync(id);

    //    if (student == null)
    //        throw new Exception("Student not found");

    //    _unitOfWork.Students.Delete(student);
    //    await _unitOfWork.CompleteAsync();
    // }
}
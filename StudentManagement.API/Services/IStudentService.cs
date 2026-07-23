using StudentManagement.API.DTOs;
using StudentManagement.API.Models;

namespace StudentManagement.API.Services;

public interface IStudentService
{
    Task<IEnumerable<Student>> GetAllAsync();

    Task<Student?> GetByIdAsync(int id);

    Task<Student> CreateAsync(StudentCreateDto dto);

    Task<bool> UpdateAsync(int id, StudentUpdateDto dto);

    Task<bool> DeleteAsync(int id);
}
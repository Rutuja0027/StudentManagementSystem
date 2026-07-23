using StudentManagement.API.DTOs;
using StudentManagement.API.Models;
using StudentManagement.API.Repositories;

namespace StudentManagement.API.Services;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _repository;
    private readonly ILogger<StudentService> _logger;

    public StudentService(
        IStudentRepository repository,
        ILogger<StudentService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<IEnumerable<Student>> GetAllAsync()
    {
        _logger.LogInformation("Fetching all students");

        return await _repository.GetAllAsync();
    }

    public async Task<Student?> GetByIdAsync(int id)
    {
        _logger.LogInformation(
            "Fetching student with ID {StudentId}", id);

        return await _repository.GetByIdAsync(id);
    }

    public async Task<Student> CreateAsync(StudentCreateDto dto)
    {
        var existingStudent =
            await _repository.GetByEmailAsync(dto.Email);

        if (existingStudent != null)
        {
            throw new InvalidOperationException(
                "A student with this email already exists.");
        }

        var student = new Student
        {
            Name = dto.Name,
            Email = dto.Email,
            Age = dto.Age,
            Course = dto.Course,
            CreatedDate = DateTime.UtcNow
        };

        return await _repository.AddAsync(student);
    }

    public async Task<bool> UpdateAsync(
        int id,
        StudentUpdateDto dto)
    {
        var student = await _repository.GetByIdAsync(id);

        if (student == null)
        {
            return false;
        }

        var existingStudent =
            await _repository.GetByEmailAsync(dto.Email);

        if (existingStudent != null &&
            existingStudent.Id != id)
        {
            throw new InvalidOperationException(
                "Another student already uses this email.");
        }

        student.Name = dto.Name;
        student.Email = dto.Email;
        student.Age = dto.Age;
        student.Course = dto.Course;

        await _repository.UpdateAsync(student);

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var student = await _repository.GetByIdAsync(id);

        if (student == null)
        {
            return false;
        }

        await _repository.DeleteAsync(student);

        return true;
    }
}
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagement.API.DTOs;
using StudentManagement.API.Services;

namespace StudentManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class StudentsController : ControllerBase
{
    private readonly IStudentService _service;

    public StudentsController(IStudentService service)
    {
        _service = service;
    }

    // GET: api/students
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var students = await _service.GetAllAsync();

        return Ok(new
        {
            success = true,
            data = students
        });
    }

    // GET: api/students/1
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var student = await _service.GetByIdAsync(id);

        if (student == null)
        {
            return NotFound(new
            {
                success = false,
                message = "Student not found."
            });
        }

        return Ok(new
        {
            success = true,
            data = student
        });
    }

    // POST: api/students
    [HttpPost]
    public async Task<IActionResult> Create(
        StudentCreateDto dto)
    {
        var student = await _service.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = student.Id },
            new
            {
                success = true,
                message = "Student created successfully.",
                data = student
            });
    }

    // PUT: api/students/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        StudentUpdateDto dto)
    {
        var updated = await _service.UpdateAsync(id, dto);

        if (!updated)
        {
            return NotFound(new
            {
                success = false,
                message = "Student not found."
            });
        }

        return Ok(new
        {
            success = true,
            message = "Student updated successfully."
        });
    }

    // DELETE: api/students/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);

        if (!deleted)
        {
            return NotFound(new
            {
                success = false,
                message = "Student not found."
            });
        }

        return Ok(new
        {
            success = true,
            message = "Student deleted successfully."
        });
    }
}
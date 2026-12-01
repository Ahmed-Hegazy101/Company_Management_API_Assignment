using Company_Management_API_Assignment.DTOs;
using Company_Management_API_Assignment.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Company_Management_API_Assignment.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class DepartmentsController : ControllerBase
{
    private readonly CompanyContext _context;

    public DepartmentsController(CompanyContext context)
    {
        _context = context;
    }

    // GET: api/departments
    [HttpGet]
    public async Task<ActionResult<IEnumerable<DepartmentDto>>> GetDepartments()
    {
        var departments = await _context.Departments
            .Select(d => new DepartmentDto
            {
                Id = d.Id,
                Name = d.Name,
                Description = d.Description
            })
            .ToListAsync();

        return Ok(departments);
    }

    // GET: api/departments/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<DepartmentDto>> GetDepartment(int id)
    {
        if (id <= 0)
        {
            return BadRequest(new { message = "Invalid department ID." });
        }

        var department = await _context.Departments
            .Where(d => d.Id == id)
            .Select(d => new DepartmentDto
            {
                Id = d.Id,
                Name = d.Name,
                Description = d.Description
            })
            .FirstOrDefaultAsync();

        if (department == null)
        {
            return NotFound(new { message = $"Department with ID {id} was not found." });
        }

        return Ok(department);
    }

    // POST: api/departments
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<DepartmentDto>> CreateDepartment([FromBody] CreateDepartmentDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var nameExists = await _context.Departments
            .AnyAsync(d => d.Name == dto.Name);

        if (nameExists)
        {
            return BadRequest(new { message = "A department with this name already exists." });
        }

        var department = new Department
        {
            Name = dto.Name.Trim(),
            Description = dto.Description?.Trim()
        };

        _context.Departments.Add(department);
        await _context.SaveChangesAsync();

        var result = new DepartmentDto
        {
            Id = department.Id,
            Name = department.Name,
            Description = department.Description
        };

        return CreatedAtAction(nameof(GetDepartment), new { id = department.Id }, result);
    }

    // PUT: api/departments/{id}
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateDepartment(int id, [FromBody] UpdateDepartmentDto dto)
    {
        if (id <= 0)
        {
            return BadRequest(new { message = "Invalid department ID." });
        }

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var department = await _context.Departments.FindAsync(id);
        if (department == null)
        {
            return NotFound(new { message = $"Department with ID {id} was not found." });
        }

        var duplicateName = await _context.Departments
            .AnyAsync(d => d.Name == dto.Name && d.Id != id);

        if (duplicateName)
        {
            return BadRequest(new { message = "Another department already uses this name." });
        }

        department.Name = dto.Name.Trim();
        department.Description = dto.Description?.Trim();

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/departments/{id}
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteDepartment(int id)
    {
        if (id <= 0)
        {
            return BadRequest(new { message = "Invalid department ID." });
        }

        var department = await _context.Departments.FindAsync(id);
        if (department == null)
        {
            return NotFound(new { message = $"Department with ID {id} was not found." });
        }

        var hasEmployees = await _context.Employees
            .AnyAsync(e => e.DepartmentId == id);

        if (hasEmployees)
        {
            return BadRequest(new { message = "Cannot delete department because employees are assigned to it." });
        }

        _context.Departments.Remove(department);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
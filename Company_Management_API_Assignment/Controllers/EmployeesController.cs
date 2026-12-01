using Company_Management_API_Assignment.DTOs;
using Company_Management_API_Assignment.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Company_Management_API_Assignment.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class EmployeesController : ControllerBase
{
    private readonly CompanyContext _context;

    public EmployeesController(CompanyContext context)
    {
        _context = context;
    }

    // GET: api/employees
    [HttpGet]
    public async Task<ActionResult<IEnumerable<EmployeeDto>>> GetEmployees()
    {
        var employees = await _context.Employees
            .Include(e => e.Department)
            .Select(e => new EmployeeDto
            {
                Id = e.Id,
                Name = e.Name,
                Email = e.Email,
                Salary = e.Salary,
                DepartmentId = e.DepartmentId,
                DepartmentName = e.Department.Name
            })
            .ToListAsync();

        return Ok(employees);
    }

    // GET: api/employees/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<EmployeeDto>> GetEmployee(int id)
    {
        if (id <= 0)
        {
            return BadRequest(new { message = "Invalid employee ID." });
        }

        var employee = await _context.Employees
            .Include(e => e.Department)
            .Where(e => e.Id == id)
            .Select(e => new EmployeeDto
            {
                Id = e.Id,
                Name = e.Name,
                Email = e.Email,
                Salary = e.Salary,
                DepartmentId = e.DepartmentId,
                DepartmentName = e.Department.Name
            })
            .FirstOrDefaultAsync();

        if (employee == null)
        {
            return NotFound(new { message = $"Employee with ID {id} was not found." });
        }

        return Ok(employee);
    }

    // GET: api/employees/department/{departmentId}
    [HttpGet("department/{departmentId:int}")]
    public async Task<ActionResult<IEnumerable<EmployeeDto>>> GetEmployeesByDepartment(int departmentId)
    {
        if (departmentId <= 0)
        {
            return BadRequest(new { message = "Invalid department ID." });
        }

        var departmentExists = await _context.Departments
            .AnyAsync(d => d.Id == departmentId);

        if (!departmentExists)
        {
            return NotFound(new { message = $"Department with ID {departmentId} was not found." });
        }

        var employees = await _context.Employees
            .Include(e => e.Department)
            .Where(e => e.DepartmentId == departmentId)
            .Select(e => new EmployeeDto
            {
                Id = e.Id,
                Name = e.Name,
                Email = e.Email,
                Salary = e.Salary,
                DepartmentId = e.DepartmentId,
                DepartmentName = e.Department.Name
            })
            .ToListAsync();

        return Ok(employees);
    }

    // POST: api/employees
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<EmployeeDto>> CreateEmployee([FromBody] CreateEmployeeDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var department = await _context.Departments.FindAsync(dto.DepartmentId);
        if (department == null)
        {
            return BadRequest(new { message = $"Department with ID {dto.DepartmentId} does not exist." });
        }

        var emailExists = await _context.Employees
            .AnyAsync(e => e.Email == dto.Email);

        if (emailExists)
        {
            return BadRequest(new { message = "An employee with this email already exists." });
        }

        var employee = new Employee
        {
            Name = dto.Name.Trim(),
            Email = dto.Email.Trim(),
            Salary = dto.Salary,
            DepartmentId = dto.DepartmentId
        };

        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();

        var result = new EmployeeDto
        {
            Id = employee.Id,
            Name = employee.Name,
            Email = employee.Email,
            Salary = employee.Salary,
            DepartmentId = employee.DepartmentId,
            DepartmentName = department.Name
        };

        return CreatedAtAction(nameof(GetEmployee), new { id = employee.Id }, result);
    }

    // PUT: api/employees/{id}
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateEmployee(int id, [FromBody] UpdateEmployeeDto dto)
    {
        if (id <= 0)
        {
            return BadRequest(new { message = "Invalid employee ID." });
        }

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var employee = await _context.Employees.FindAsync(id);
        if (employee == null)
        {
            return NotFound(new { message = $"Employee with ID {id} was not found." });
        }

        var departmentExists = await _context.Departments
            .AnyAsync(d => d.Id == dto.DepartmentId);

        if (!departmentExists)
        {
            return BadRequest(new { message = $"Department with ID {dto.DepartmentId} does not exist." });
        }

        var duplicateEmail = await _context.Employees
            .AnyAsync(e => e.Email == dto.Email && e.Id != id);

        if (duplicateEmail)
        {
            return BadRequest(new { message = "Another employee already uses this email." });
        }

        employee.Name = dto.Name.Trim();
        employee.Email = dto.Email.Trim();
        employee.Salary = dto.Salary;
        employee.DepartmentId = dto.DepartmentId;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/employees/{id}
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteEmployee(int id)
    {
        if (id <= 0)
        {
            return BadRequest(new { message = "Invalid employee ID." });
        }

        var employee = await _context.Employees.FindAsync(id);
        if (employee == null)
        {
            return NotFound(new { message = $"Employee with ID {id} was not found." });
        }

        _context.Employees.Remove(employee);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
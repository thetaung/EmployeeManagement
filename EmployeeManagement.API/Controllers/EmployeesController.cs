using EmployeeManagement.API.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeesController : ControllerBase
{
    // Static list simulating Database storage
    private static readonly List<Employee> Employees = new()
    {
        new Employee { Id = 1, EmployeeCode = "EMP001", Name = "Aung Aung", Email = "aung@gmail.com", Phone = "0912345678", Salary = 500000 },
        new Employee { Id = 2, EmployeeCode = "EMP002", Name = "Mya Mya", Email = "mya@gmail.com", Phone = "0987654321", Salary = 600000 }
    };

    // GET: api/employees
    [HttpGet]
    public ActionResult<IEnumerable<Employee>> GetAll()
    {
        return Ok(Employees);
    }

    // GET: api/employees/1
    [HttpGet("{id:int}")]
    public ActionResult<Employee> GetById(int id)
    {
        var employee = Employees.FirstOrDefault(e => e.Id == id);
        if (employee == null)
        {
            return NotFound(new { Message = $"Employee with ID {id} not found." });
        }
        return Ok(employee);
    }

    // POST: api/employees
    [HttpPost]
    public ActionResult<Employee> Create([FromBody] Employee newEmployee)
    {
        newEmployee.Id = Employees.Max(e => e.Id) + 1;
        newEmployee.CreatedDate = DateTime.UtcNow;
        Employees.Add(newEmployee);

        return CreatedAtAction(nameof(GetById), new { id = newEmployee.Id }, newEmployee);
    }

    // PUT: api/employees/1
    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] Employee updatedEmployee)
    {
        var existing = Employees.FirstOrDefault(e => e.Id == id);
        if (existing == null)
        {
            return NotFound();
        }

        existing.Name = updatedEmployee.Name;
        existing.Email = updatedEmployee.Email;
        existing.Phone = updatedEmployee.Phone;
        existing.Salary = updatedEmployee.Salary;

        return NoContent(); // 204 NoContent standard for successful update
    }

    // DELETE: api/employees/1
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var existing = Employees.FirstOrDefault(e => e.Id == id);
        if (existing == null)
        {
            return NotFound();
        }

        Employees.Remove(existing);
        return NoContent();
    }
}
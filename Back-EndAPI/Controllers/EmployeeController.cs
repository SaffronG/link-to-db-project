using ClassLibrary.DTOs;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/employees")] // Consistent naming
public class EmployeeController : ControllerBase
{
    private readonly EmployeeService _employeeService;

    public EmployeeController(EmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    [HttpGet]
    public async Task<ActionResult<List<EmployeeDTO>>> GetEmployees()
    {
        var employees = await _employeeService.GetEmployeesAsync();
        return Ok(employees);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEmployee(Guid id) // Fix: Guid (uppercase)
    {
        // Fix: Service must return Task<bool> for this assignment to work
        bool success = await _employeeService.DeleteEmployeeAsync(id);    

        if (!success) return NotFound();

        return NoContent();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateEmployee(Guid id, [FromBody] EmployeeDTO employeeDTO) 
    {
        if (employeeDTO == null) return BadRequest();

        // Fix: Service must return Task<EmployeeDTO?>
        var updatedEmployee = await _employeeService.UpdateEmployeeAsync(id, employeeDTO);

        if (updatedEmployee == null) return NotFound();

        return Ok(updatedEmployee);
    }

    [HttpPost]
    public async Task<IActionResult> AddEmployee([FromBody] EmployeeDTO employeeDTO) 
    {
        if (employeeDTO == null) return BadRequest();

        // Fix: Service must return Task<EmployeeDTO>
        var newEmployee = await _employeeService.AddEmployeeAsync(employeeDTO);

        return CreatedAtAction(nameof(GetEmployees), new { id = newEmployee.Id }, newEmployee);
    }
}

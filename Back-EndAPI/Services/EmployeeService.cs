using ClassLibrary.DTOs;
using ClassLibrary.Entities; // Assuming your Entity is here
using Microsoft.EntityFrameworkCore;

public class EmployeeService 
{
    private readonly AppDbContext _db;

    public EmployeeService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<EmployeeDTO>> GetEmployeesAsync()
    {
        return await _db.Employees
            .AsNoTracking() // Good practice for read-only calls
            .Select(e => new EmployeeDTO
            {
                Id = e.Id,
                FirstName = e.FirstName,
                LastName = e.LastName,
                Email = e.Email,
                Phone = e.Phone,
                JobTitle = e.JobTitle,
                Salary = e.Salary,
                HireDate = e.HireDate,
                IsActive = e.IsActive,
                CreatedAt = e.CreatedAt,
                UpdatedAt = e.UpdatedAt,
            })
            .ToListAsync();
    }

    public async Task<bool> DeleteEmployeeAsync(Guid id)
{
    var entity = await _db.Employees.FindAsync(id);
    if (entity == null) return false;

    _db.Employees.Remove(entity);
    await _db.SaveChangesAsync();
    return true;
}

    public async Task<EmployeeDTO> AddEmployeeAsync(EmployeeDTO dto) 
{
    var entity = new EmployeeEntity { /* mapping */ };
    _db.Employees.Add(entity);
    await _db.SaveChangesAsync();
    
    dto.Id = entity.Id; // Ensure the DTO has the new ID
    return dto; // Now 'var newEmployee' in Controller has a value!
}

    public async Task<EmployeeDTO?> UpdateEmployeeAsync(Guid id, EmployeeDTO dto) 
{
    var entity = await _db.Employees.FindAsync(id);
    if (entity == null) return null;

    // ... perform updates ...
    await _db.SaveChangesAsync();
    return dto;
}
}

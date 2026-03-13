using Back_EndAPI.Data;
using ClassLibrary.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Back_EndAPI.Services
{
    public class CharacterService(AppDbContext ctxt)
    {
        private readonly AppDbContext _context = ctxt;

        public async Task<List<EmployeeDTO>> GetEmployeesAsync()
        {
            return await _context.Employees.Select(e => new EmployeeDTO(e.Id, e.Name, e.Birthdate, e.Ssn, e.Hiredate, e.Terminationdate)).ToListAsync();
        }
        public async Task<EmployeeDTO> GetEmployeeByIdAsync(int id)
        {
            return await _context.Employees
                .Select(e => new EmployeeDTO(e.Id, e.Name, e.Birthdate, e.Ssn, e.Hiredate, e.Terminationdate))
                .FirstOrDefaultAsync(e => e.Id == id) ?? throw new KeyNotFoundException($"Employee with id of {id} not found!");
        }
        public async Task<List<RoleDTO>> GetRolesAsync()
        {
            return await _context.Roles.Select(r => new RoleDTO(r.Id, r.Name, r.Description)).ToListAsync();
        }
        public async Task<RoleDTO> GetRoleByIdAsync(int id)
        {
            return await _context.Roles
                 .Select(e => new RoleDTO(e.Id, e.Name, e.Description))
                 .FirstOrDefaultAsync(r => r.Id == id) ?? throw new KeyNotFoundException($"Role with id of {id} not found!");
        }
        public async Task<List<RolePermissionDTO>> GetPermissionsAsync()
        {
            return await _context.RolePermissions.Select(r => new RolePermissionDTO(r.Id, r.RoleId, r.PermissionId)).ToListAsync();
        }
        public async Task<RolePermissionDTO> GetPermissionByIdAsync(int id)
        {
            return await _context.RolePermissions.Select(r => new RolePermissionDTO(r.Id, r.RoleId, r.PermissionId)).FirstOrDefaultAsync(r => r.Id == id) ?? throw new KeyNotFoundException($"Permission with id of {id} not found!");
        }
        public async Task<EmployeeRolesDTO> GetEmployeeRolesPermissionsAsync(int id)
        {
            var employee = await _context.Employees
                .Where(e => e.Id == id)
                .Select(e => new EmployeeRolesDTO(
                    e.Id,
                    e.Name,
                    e.EmployeeRoles.Select(er =>
                        new RoleWithPermissionsDTO(
                            er.Role.Id,
                            er.Role.Name,
                            er.Role.RolePermissions.Select(rp =>
                                new PermissionDTO(
                                    rp.Permission.Id,
                                    rp.Permission.PermissionName
                                )
                            ).ToList()
                        )
                    ).ToList()
                ))
                .FirstOrDefaultAsync();

            return employee ?? throw new KeyNotFoundException($"Employee with id {id} not found!");
        }
    }
}
using Back_EndAPI.Data;
using ClassLibrary.DTOs;
using Microsoft.AspNetCore.Mvc;
using Back_EndAPI.Services;

namespace Back_EndAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController(AppDbContext ctxt) : ControllerBase
    {
        public readonly AppDbContext _context = ctxt;

        private readonly CharacterService _service = new(ctxt);

        [HttpGet]
        public async Task<ActionResult<List<EmployeeDTO>>> GetEmployees()
        {
            var output = await _service.GetEmployeesAsync();
            return Ok(output);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EmployeeDTO>> GetEmployee(int id)
        {
            try
            {
                EmployeeDTO output = await _service.GetEmployeeByIdAsync(id);
                return Ok(output);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet("roles")]
        public async Task<ActionResult<List<RoleDTO>>> GetRoles()
        {
            var output = await _service.GetRolesAsync();
            return Ok(output);
        }

        [HttpGet("roles/{id}")]
        public async Task<ActionResult<RoleDTO>> GetRole(int id)
        {
            try
            {
                RoleDTO output = await _service.GetRoleByIdAsync(id);
                return Ok(output);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet("permissions")]
        public async Task<ActionResult<List<RolePermissionDTO>>> GetPermissions()
        {
            var output = await _service.GetPermissionsAsync();
            return Ok(output);
        }

        [HttpGet("permissions/{id}")]
        public async Task<ActionResult<RolePermissionDTO>> GetPermission(int id)
        {
            try
            {
                RolePermissionDTO output = await _service.GetPermissionByIdAsync(id);
                return Ok(output);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        [HttpGet("{id}/roles-permissions")]
        public async Task<ActionResult<EmployeeRolesDTO>> GetEmployeeRolesPermissions(int id)
        {
            try
            {
                var output = await _service.GetEmployeeRolesPermissionsAsync(id);
                return Ok(output);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}
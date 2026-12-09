

using EmployeeManagement.API.DTOs;
using EmployeeManagement.API.Models;

namespace EmployeeManagement.API.Repositories;

public interface IEmployeeRepository
{
    Task<PagedResultDto<Employee>> GetPagedAsync(
        EmployeeQueryDto query);
    Task<List<Employee>> GetAllAsync();

    Task<Employee?> GetByIdAsync(int id);

    Task<Employee> AddAsync(Employee employee);

    Task UpdateAsync(Employee employee);

    Task DeleteAsync(Employee employee);

    Task<bool> EmailExistsAsync(
        string email,
        int? excludeEmployeeId = null);
}

using EmployeeManagement.API.Data;
using EmployeeManagement.API.DTOs;
using EmployeeManagement.API.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.API.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly ApplicationDbContext _context;
        public EmployeeRepository(ApplicationDbContext context) {
            _context = context;
        }
        public async Task<Employee> AddAsync(Employee employee)
        {
            await _context.Employees.AddAsync(employee);
            await _context.SaveChangesAsync();
            return employee;
        }

        public async Task DeleteAsync(Employee employee)
        {
            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> EmailExistsAsync(string email, int? excludeEmployeeId = null)
        {
            return await _context.Employees
                .AsNoTracking()
                .AnyAsync(e => e.Email == email && (!excludeEmployeeId.HasValue || e.Id != excludeEmployeeId.Value));
        }

        public async Task<List<Employee>> GetAllAsync()
        {
            return await _context.Employees.AsNoTracking().OrderBy(e => e.Id).ToListAsync();
        }

        public async Task<Employee?> GetByIdAsync(int id)
        {
            return await _context.Employees.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task UpdateAsync(Employee employee)
        {
            _context.Employees.Update(employee);

            await _context.SaveChangesAsync();
        }
        public async Task<PagedResultDto<Employee>> GetPagedAsync(
    EmployeeQueryDto query)
        {
            var pageNumber = Math.Max(1, query.PageNumber);

            var pageSize = Math.Clamp(query.PageSize, 1, 100);

            IQueryable<Employee> employees =
                _context.Employees.AsNoTracking();

            // SEARCH
            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var search = query.Search.Trim();

                employees = employees.Where(e =>
                    e.Name.Contains(search) ||
                    e.Email.Contains(search) ||
                    e.Department.Contains(search));
            }

            // TOTAL RECORDS BEFORE PAGINATION
            var totalRecords = await employees.CountAsync();

            // SORTING - ALLOWLIST
            var sortBy = query.SortBy?.ToLowerInvariant();

            var descending =
                query.SortDirection.Equals(
                    "desc",
                    StringComparison.OrdinalIgnoreCase);

            employees = sortBy switch
            {
                "name" => descending
                    ? employees.OrderByDescending(e => e.Name).ThenBy(e => e.Id)
                    : employees.OrderBy(e => e.Name).ThenBy(e => e.Id),

                "email" => descending
                    ? employees.OrderByDescending(e => e.Email).ThenBy(e => e.Id)
                    : employees.OrderBy(e => e.Email).ThenBy(e => e.Id),

                "department" => descending
                    ? employees.OrderByDescending(e => e.Department).ThenBy(e => e.Id)
                    : employees.OrderBy(e => e.Department).ThenBy(e => e.Id),

                "salary" => descending
                    ? employees.OrderByDescending(e => e.Salary).ThenBy(e => e.Id)
                    : employees.OrderBy(e => e.Salary).ThenBy(e => e.Id),

                _ => descending
                    ? employees.OrderByDescending(e => e.Id)
                    : employees.OrderBy(e => e.Id)
            };

            // PAGINATION
            var items = await employees
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResultDto<Employee>
            {
                Items = items,
                TotalRecords = totalRecords,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }
    }
}

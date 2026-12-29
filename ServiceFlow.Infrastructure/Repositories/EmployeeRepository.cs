using Microsoft.EntityFrameworkCore;
using ServiceFlow.Application.Common;
using ServiceFlow.Application.DTOs.EmployeeDTOs;
using ServiceFlow.Application.Models;
using ServiceFlow.Application.ServicesInterfaces;
using ServiceFlow.Infrastructure.Entities;

namespace ServiceFlow.Infrastructure.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly ServiceFlowDbContext _dbContext;

        public EmployeeRepository(ServiceFlowDbContext dbContext)
        {
            _dbContext = dbContext;
        }


        private IQueryable<EmployeeDTO> GetEmployeesQuery()
        {
            return _dbContext.Users
                .Where(u => u.Roles.Any(
                    r => r.RoleId == (int)enRole.Employee))
                .Select(u => new EmployeeDTO
                {
                    EmployeeId = u.UserId,
                    FirstName = u.Person.FirstName,
                    LastName = u.Person.Lastname,
                    PhoneNumber = u.Person.PhoneNumber,
                    Email = u.Person.Email,
                    City = u.Person.City,
                    Username = u.UserName,
                    IsActive = u.IsActive,
                    CreatedAt = u.CreatedAt,
                    TotalAssignedAppointments =
                        u.AppointmentAssignedByEmployees.Count
                });
        }


        public async Task<Result> isEmployeeUnique(
            MEmployee employee)
        {
            if (await Utility.isUserNameExist(
                employee.user.userName, _dbContext))
                return Result.Failure(
                    enErrorType.conflict,
                    "Username already exists.");


            if (await Utility.isPhoneNumberExist(
                employee.Person.phoneNumber, _dbContext))
                return Result.Failure(
                    enErrorType.conflict,
                    "Phone number already exists.");


            if (!string.IsNullOrWhiteSpace(employee.Person.Email))
            {
                if (await Utility.isEmailExist(
                    employee.Person.Email, _dbContext))
                    return Result.Failure(
                        enErrorType.conflict,
                        "Email already exists.");
            }

            return Result.Success();
        }


        public async Task<Result> createEmployee(
            MEmployee employee)
        {
            Person person = new Person
            {
                FirstName = employee.Person.firstName,
                Lastname = employee.Person.lastName,
                PhoneNumber = employee.Person.phoneNumber,
                Email = employee.Person.Email,
                City = employee.Person.city
            };


            var role = await _dbContext.Roles
                .SingleAsync(r =>
                    r.RoleId == (int)enRole.Employee);


            User user = new User
            {
                Person = person,
                UserName = employee.user.userName,
                HashedPassword = employee.user.hashedPassword,
                IsActive = employee.user.isActive,
                CreatedAt = employee.user.createdAT,
                Roles = new List<Role> { role }
            };


            _dbContext.Users.Add(user);

            await _dbContext.SaveChangesAsync();

            return Result.Success();
        }


        public async Task<Result<EmployeeDTO>>
            getEmployeeDetails(int employeeID)
        {
            var employee = await GetEmployeesQuery()
                .FirstOrDefaultAsync(
                    e => e.EmployeeId == employeeID);

            if (employee == null)
                return Result<EmployeeDTO>.Failure(
                    enErrorType.notfound,
                    "No employee exists with that ID.");

            return Result<EmployeeDTO>.Success(employee);
        }


        public async Task<Result<EmployeesListDTO>>
            getEmployees(
                int pageNumber,
                int pageSize,
                bool? isActive)
        {
            var query = GetEmployeesQuery();

            if (isActive.HasValue)
                query = query.Where(
                    e => e.IsActive == isActive.Value);


            int totalCount = await query.CountAsync();

            int totalPages =
                (int)Math.Ceiling((double)totalCount / pageSize);


            var employees = await query
                .OrderBy(e => e.EmployeeId)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();


            return Result<EmployeesListDTO>.Success(
                new EmployeesListDTO
                {
                    Employees = employees,
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    TotalCount = totalCount,
                    TotalPages = totalPages
                });
        }
    }
}

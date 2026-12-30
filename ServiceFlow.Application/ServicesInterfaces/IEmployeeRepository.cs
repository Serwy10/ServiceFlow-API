using ServiceFlow.Application.Common;
using ServiceFlow.Application.DTOs.EmployeeDTOs;
using ServiceFlow.Application.Models;

namespace ServiceFlow.Application.ServicesInterfaces
{
    public interface IEmployeeRepository
    {
        Task<Result> createEmployee(MEmployee employee);

        Task<Result> isEmployeeUnique(MEmployee employee);

        Task<Result<EmployeeDTO>> getEmployeeDetails(
            int employeeID);

        Task<Result<EmployeesListDTO>> getEmployees(
            int pageNumber,
            int pageSize,
            bool? isActive);
    }
}
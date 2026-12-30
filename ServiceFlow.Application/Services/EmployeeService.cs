using ServiceFlow.Application.Common;
using ServiceFlow.Application.DTOs.EmployeeDTOs;
using ServiceFlow.Application.Models;
using ServiceFlow.Application.ServicesInterfaces;

namespace ServiceFlow.Application.Services
{
    public class EmployeeService
    {
        private readonly IEmployeeRepository _employeeRepo;

        public EmployeeService(IEmployeeRepository employeeRepo)
        {
            _employeeRepo = employeeRepo;
        }

        public async Task<Result> createEmployee(
            createEmployeeDTO employeeDTO)
        {
            if (!string.IsNullOrWhiteSpace(employeeDTO.email))
            {
                if (!checkEmailValidation.IsValidEmail(employeeDTO.email))
                    return Result.Failure(
                        enErrorType.validation,
                        "Invalid Email");
            }
            else
                employeeDTO.email = null;


            string? normalizedPhone =
                phoneNumberValidation.NormalizePhoneNumber(
                    employeeDTO.phoneNumber);

            if (normalizedPhone == null)
                return Result.Failure(
                    enErrorType.validation,
                    "Invalid Phone Number");


            Result isValidPassword =
                passwordUtilites.isvalid(employeeDTO.password);

            if (!isValidPassword.isSuccsess)
                return isValidPassword;


            string hashedPassword =
                passwordUtilites.hashPassword(
                    employeeDTO.userName,
                    employeeDTO.password);


            MEmployee employee = new MEmployee
            {
                Person = new MPerson(
                    employeeDTO.firstName,
                    employeeDTO.lastName,
                    normalizedPhone,
                    employeeDTO.email,
                    employeeDTO.city),

                user = new MUser(
                    employeeDTO.userName,
                    hashedPassword,
                    true,
                    DateTime.UtcNow,
                    new List<enRole> { enRole.Employee })
            };


            Result isUnique =
                await _employeeRepo.isEmployeeUnique(employee);

            if (!isUnique.isSuccsess)
                return isUnique;


            return await _employeeRepo.createEmployee(employee);
        }


        public async Task<Result<EmployeeDTO>>
            getEmployeeDetails(int employeeID)
        {
            return await _employeeRepo.getEmployeeDetails(employeeID);
        }


        public async Task<Result<EmployeesListDTO>>
            getEmployees(
                int pageNumber,
                int pageSize,
                bool? isActive)
        {
            return await _employeeRepo.getEmployees(
                pageNumber,
                pageSize,
                isActive);
        }
    }
}
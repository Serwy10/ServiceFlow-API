using ServiceFlow.Application.Common;
using ServiceFlow.Application.DTOs.ManagerDTOs;
using ServiceFlow.Application.Models;
using ServiceFlow.Application.ServicesInterfaces;

namespace ServiceFlow.Application.Services
{
    public class ManagerService
    {
        private readonly IManagerRepository _managerRepo;

        public ManagerService(IManagerRepository managerRepo)
        {
            _managerRepo = managerRepo;
        }


        public async Task<Result> createManager(
            createManagerDTO managerDTO)
        {
            if (string.IsNullOrWhiteSpace(managerDTO.email))
                managerDTO.email = null;


            string? normalizedPhone =
                phoneNumberValidation.NormalizePhoneNumber(
                    managerDTO.phoneNumber);

            if (normalizedPhone == null)
                return Result.Failure(
                    enErrorType.validation,
                    "Invalid Phone Number");


            Result isValidPassword =
                passwordUtilites.isvalid(managerDTO.password);

            if (!isValidPassword.isSuccsess)
                return isValidPassword;


            string hashedPassword =
                passwordUtilites.hashPassword(
                    managerDTO.userName,
                    managerDTO.password);


            MManager manager = new MManager
            {
                Person = new MPerson(
                    managerDTO.firstName,
                    managerDTO.lastName,
                    normalizedPhone,
                    managerDTO.email,
                    managerDTO.city),

                user = new MUser(
                    managerDTO.userName,
                    hashedPassword,
                    true,
                    DateTime.UtcNow,
                    new List<enRole> { enRole.Manager })
            };


            Result isUnique =
                await _managerRepo.isManagerUnique(manager);

            if (!isUnique.isSuccsess)
                return isUnique;


            return await _managerRepo.createManager(manager);
        }


        public async Task<Result<ManagersListDTO>>
            getManagers(
                int pageNumber,
                int pageSize,
                bool? isActive)
        {
            return await _managerRepo.getManagers(
                pageNumber,
                pageSize,
                isActive);
        }
    }
}

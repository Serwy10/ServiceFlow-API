using System;
using System.Collections.Generic;
using System.Text;
using ServiceFlow.Application.Common;
using ServiceFlow.Application.DTOs.TechnicanDTOs;
using ServiceFlow.Application.Models;
using ServiceFlow.Application.ServicesInterfaces;

namespace ServiceFlow.Application.Services
{

    
    public class TechnicanService
    {
        private readonly ITechnicanRepository _technicanRepo;
        public TechnicanService(ITechnicanRepository technicanRepository) 
        {
            _technicanRepo= technicanRepository;
        }
        public async Task<Result>createTechnican(createTechnicanDTO createTechnicanDTO)
        {
            if (!createTechnicanDTO.ServiceTypeIds.Any())
                return Result.Failure(enErrorType.validation, "Technican should have ATLeast one specialization");

            if (createTechnicanDTO.ServiceTypeIds.ToHashSet().Count !=createTechnicanDTO.ServiceTypeIds.Count)
            {
                return Result.Failure(
                    enErrorType.validation,
                    "Duplicate Specialization type IDs are not allowed.");
            }

            List<enSpecializations> specializations = createTechnicanDTO.ServiceTypeIds.Select(i => (enSpecializations)i).ToList();

            bool TechnicanValid = await _technicanRepo.isTechnicanHasValidSpecializations(specializations.Select(e => (int)e).ToList());

                if (!TechnicanValid)
                return Result.Failure(enErrorType.validation, "One or more service types are invalid or inactive.");

            if (!string.IsNullOrWhiteSpace(createTechnicanDTO.email))
            {
                if (!checkEmailValidation.IsValidEmail(createTechnicanDTO.email))
                    return Result.Failure(enErrorType.validation, "invalid Email");
            }
            else
                createTechnicanDTO.email = null;


            string? normlizedPhone = phoneNumberValidation.NormalizePhoneNumber(createTechnicanDTO.phoneNumber);

            if(normlizedPhone == null)
                return Result.Failure(enErrorType.validation, "invalid Phone Number");


            Result isValidPassword = passwordUtilites.isvalid(createTechnicanDTO.password);

            if (!isValidPassword.isSuccsess)
                return isValidPassword;

            string hashedPassword=passwordUtilites.hashPassword(createTechnicanDTO.userName,createTechnicanDTO.password);

           
            MTechnican technican=new MTechnican(new MPerson(createTechnicanDTO.firstName,createTechnicanDTO.lastName,
                normlizedPhone,createTechnicanDTO.email,createTechnicanDTO.city) , new MUser(createTechnicanDTO.userName,hashedPassword,true,DateTime.UtcNow,
                new List<enRole>() { enRole.Technican}),specializations);


            Result isUnique=await _technicanRepo.isTechnicanUnique(technican);

            if (!isUnique.isSuccsess)
                return isUnique;

            Result technicanCreation =await _technicanRepo.createTechnican(technican);

                return technicanCreation;

        }

        public async Task<Result<TechnicanDetailsDTO>>getTechnicanDetails(int techncianUserID)
        {

            return await _technicanRepo.getTechnicanDetails(techncianUserID);

        }

        public async Task<Result<TechniciansListDTO>>getTechnicans(int pageNumber,int pageSize,bool? isActive,int?servicetypeID)
        {
            return await _technicanRepo.getTechniciansList(pageNumber, pageSize, isActive,servicetypeID);
        }

        public async Task<Result>updateTechnicanSpecializations(int technicanID,List<enSpecializations>specializations)
        {
            if (!specializations.Any())
                return Result.Failure(enErrorType.validation, "technican should have atleast 1 specialization");
            
            if(specializations.ToHashSet().Count!=specializations.Count)
                 return Result.Failure(
                    enErrorType.validation,
                    "Duplicate Specialization type IDs are not allowed.");

            if (!await _technicanRepo.isTechnicanHasValidSpecializations(specializations.Select(s => (int)s).ToList()))
                return Result.Failure(enErrorType.validation, "One or more service types are invalid or inactive.");

            return await _technicanRepo.updateTechnicanSpecializations(technicanID, specializations);
        }
    }
}

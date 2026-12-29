using System;
using System.Collections.Generic;
using System.Text;
using ServiceFlow.Application.Common;
using ServiceFlow.Application.DTOs.PersonDTOs;
using ServiceFlow.Application.Models;
using ServiceFlow.Application.ServicesInterfaces;

namespace ServiceFlow.Application.Services
{
    public class PersonService
    {
        private readonly IPersonRepository _personRepository;
        public PersonService(IPersonRepository personRepository) { _personRepository = personRepository; }

        public async Task<Result>updatePersonalInfo(int personID,PutpersonalInfoDTO infoDTO)
        {
            

            if(!string.IsNullOrWhiteSpace(infoDTO.email))
            {
                if (!checkEmailValidation.IsValidEmail(infoDTO.email))
                    return Result.Failure(enErrorType.validation, "Invalid Email");
            }

            string? normlizedNumber = phoneNumberValidation.NormalizePhoneNumber(infoDTO.phone);

            if (normlizedNumber == null)
                return Result.Failure(enErrorType.validation, "Invalid Phone Number");

            MPerson person=new MPerson(personID,infoDTO.firstName,infoDTO.lastName,normlizedNumber,infoDTO.email,infoDTO.city);

            Result uniqnessResult=await _personRepository.isPersonUnique(person);

            if (!uniqnessResult.isSuccsess)
                return uniqnessResult;


            return await _personRepository.updatePersonalInfo(person);


        }

        public async Task<Result>partialUpdatePerson(int personID,partialPersonUpdateDTO updateDTO)
        {
            if(!string.IsNullOrWhiteSpace(updateDTO.PhoneNumber))
            {
                string? normlizedPhone = phoneNumberValidation.NormalizePhoneNumber(updateDTO.PhoneNumber);
                if (normlizedPhone == null)
                    return Result.Failure(enErrorType.validation, "inValid Phone Number");

                updateDTO.PhoneNumber = normlizedPhone;
            }

            Result result =await _personRepository.isPersonUniquePartially(personID, updateDTO);

            if (!result.isSuccsess)
                return result;

           return await _personRepository.PartialupdatePersonalInfo(personID, updateDTO);
        }
    }
}

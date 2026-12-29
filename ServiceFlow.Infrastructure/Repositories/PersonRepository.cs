using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using ServiceFlow.Application.Common;
using ServiceFlow.Application.DTOs.PersonDTOs;
using ServiceFlow.Application.Models;
using ServiceFlow.Application.ServicesInterfaces;
using ServiceFlow.Infrastructure.Entities;

namespace ServiceFlow.Infrastructure.Repositories
{
    
    public class PersonRepository:IPersonRepository
    {
        private readonly ServiceFlowDbContext _dbContext;
        public PersonRepository(ServiceFlowDbContext dbContext) { _dbContext = dbContext; }

       async public Task<Result> isPersonUniquePartially(int personID, partialPersonUpdateDTO personUpdateDTO)
        {
            if (!string.IsNullOrWhiteSpace(personUpdateDTO.PhoneNumber))
            {
                if (await Utility.isPhoneNumberExist(personID,personUpdateDTO.PhoneNumber, _dbContext))
                    return Result.Failure(enErrorType.conflict, "This phone number already exist");
            }

            if (!string.IsNullOrWhiteSpace(personUpdateDTO.Email))
            {
                if (await Utility.isEmailExist(personID, personUpdateDTO.Email, _dbContext))
                    return Result.Failure(enErrorType.conflict, "This Email already exist");
            }

            return Result.Success();
        }

        async Task<Result> IPersonRepository.isPersonUnique(MPerson person)
        {
            if (await Utility.isPhoneNumberExist(person.personID, person.phoneNumber, _dbContext))
                return Result.Failure(enErrorType.conflict, "This Phone Number Already exists");

            if (!string.IsNullOrWhiteSpace(person.Email))
            {
                if(await Utility.isEmailExist(person.personID,person.Email,_dbContext))
                return Result.Failure(enErrorType.conflict, "This Email already exists");
            }
            return Result.Success();
        }

        async Task<Result> IPersonRepository.PartialupdatePersonalInfo(int personID, partialPersonUpdateDTO dto)
        {

            Person person = new Person() { PersonId = personID };

            _dbContext.People.Attach(person);

            if(!string.IsNullOrWhiteSpace(dto.FirstName))
                person.FirstName= dto.FirstName;
            if(!string.IsNullOrWhiteSpace(dto.LastName))
                person.Lastname= dto.LastName;
            if(!string.IsNullOrWhiteSpace(dto.PhoneNumber))
                person.PhoneNumber= dto.PhoneNumber;
            if(!string.IsNullOrWhiteSpace(dto.Email))
                person.Email= dto.Email;
            if(!string.IsNullOrWhiteSpace(dto.City))
                person.City= dto.City;

            await _dbContext.SaveChangesAsync();
            return Result.Success();
        }

        async Task<Result> IPersonRepository.updatePersonalInfo(MPerson person)
        {
            
            Person person1= new Person() {PersonId=person.personID,FirstName=person.firstName , Lastname=person.lastName , PhoneNumber=person.phoneNumber ,  Email=person.Email 
                , City=person.city };

            _dbContext.People.Update(person1);

            await _dbContext.SaveChangesAsync();

            return Result.Success();
        }
    }
}

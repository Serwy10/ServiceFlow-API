using System;
using System.Collections.Generic;
using System.Text;
using ServiceFlow.Application.Common;
using ServiceFlow.Application.DTOs.PersonDTOs;
using ServiceFlow.Application.Models;

namespace ServiceFlow.Application.ServicesInterfaces
{
    public interface IPersonRepository
    {

        public Task<Result>updatePersonalInfo(MPerson person);

        public Task<Result> PartialupdatePersonalInfo(int personID,partialPersonUpdateDTO dto);

        public Task<Result> isPersonUnique(MPerson person);

        public Task<Result> isPersonUniquePartially(int personID,partialPersonUpdateDTO personUpdateDTO);

        
    }
}

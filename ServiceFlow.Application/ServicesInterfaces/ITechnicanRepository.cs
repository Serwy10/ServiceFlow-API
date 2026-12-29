using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using ServiceFlow.Application.Common;
using ServiceFlow.Application.DTOs.TechnicanDTOs;
using ServiceFlow.Application.Models;

namespace ServiceFlow.Application.ServicesInterfaces
{
    public interface ITechnicanRepository
    {
        public Task<Result> createTechnican(MTechnican technican);

        public Task<Result> isTechnicanUnique(MTechnican technican);

        public Task<bool> isTechnicanHasValidSpecializations(ICollection<int> specializations);

        public Task<Result<TechnicanDetailsDTO>> getTechnicanDetails(int technicanUserID);

        public Task<Result<TechniciansListDTO>> getTechniciansList(int pageNumber, int pageSize, bool? isactive, int? serviceTypeID);

        public Task<Result> updateTechnicanSpecializations(int technicanID,List<enSpecializations> specializations);
    }
}

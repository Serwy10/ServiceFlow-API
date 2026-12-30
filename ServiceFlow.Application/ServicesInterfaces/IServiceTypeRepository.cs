using System;
using System.Collections.Generic;
using System.Text;
using ServiceFlow.Application.Common;
using ServiceFlow.Application.DTOs.ServiceTypeDTOs;
using ServiceFlow.Application.Models;

namespace ServiceFlow.Application.ServicesInterfaces
{
    public interface IServiceTypeRepository
    {
        public Task<Result<int>> createNewService(MServiceType servicetype);

        public Task<Result> updateService(MServiceType servicetype);

        public Task<Result> partialUpdateService(int serviceTypeID, PartialUpdateServiceType updateServiceType);

        public Task<Result> isServiceUnique(string serviceName);

        public Task<Result> isServiceUniqueInUpdateCase(int serviceID,string serviceName);

        public Task<Result> ActivateService(int  serviceId);

        public Task<Result>DeActivateService(int serviceId);

        public Task<Result<ServiceTypeDTO>>getserviceTypeInfo(int serviceID);
        public Task<List< ServiceTypeDTO>>getserviceTypesInfos(bool? isActive);
        
    }
}

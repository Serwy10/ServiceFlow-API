using System;
using System.Collections.Generic;
using System.Text;
using ServiceFlow.Application.Common;
using ServiceFlow.Application.DTOs.ServiceTypeDTOs;
using ServiceFlow.Application.Models;
using ServiceFlow.Application.ServicesInterfaces;

namespace ServiceFlow.Application.Services
{
    public class ServiceTypeService
    {
        private readonly IServiceTypeRepository _serviceTypeRepo;
        public ServiceTypeService(IServiceTypeRepository serviceTypeRepository) { _serviceTypeRepo = serviceTypeRepository; }

        public async Task<Result<int>>CreateNewService(CreateUpdateServiceType serviceTypeDTO)
        {
            Result result = await _serviceTypeRepo.isServiceUnique(serviceTypeDTO.serviceType);

            if (!result.isSuccsess)
                return Result<int>.Failure(result.errorType!.Value,result.errorMessage!);

            MServiceType serviceType = 
                new MServiceType(serviceTypeDTO.serviceType, serviceTypeDTO.DefaultVisitFee, serviceTypeDTO.visitDurationMinutes, true);

           return await _serviceTypeRepo.createNewService(serviceType);


        }


        public async Task<Result>updateServiceInfo(int serviceTypeID,CreateUpdateServiceType serviceTypeDTO)
        {
            Result uniqnessResult=await _serviceTypeRepo.isServiceUniqueInUpdateCase(serviceTypeID, serviceTypeDTO.serviceType);

            if (!uniqnessResult.isSuccsess)
                return uniqnessResult;

            MServiceType mService = new MServiceType(serviceTypeID, serviceTypeDTO.serviceType, serviceTypeDTO.DefaultVisitFee,
                serviceTypeDTO.visitDurationMinutes
                );

            return await _serviceTypeRepo.updateService(mService);
        }

        public async Task<Result>PartialUpdateServiceInfo(int serviceTypeID,PartialUpdateServiceType partialUpdateServiceTypeDTO)
        {
            if(!string.IsNullOrWhiteSpace(partialUpdateServiceTypeDTO.serviceType))
            {
                Result uniqnessResult = await _serviceTypeRepo.isServiceUniqueInUpdateCase(serviceTypeID, partialUpdateServiceTypeDTO.serviceType.Trim());
                if (!uniqnessResult.isSuccsess)
                    return uniqnessResult;
            }

            return await _serviceTypeRepo.partialUpdateService(serviceTypeID, partialUpdateServiceTypeDTO);
        }

        public async Task<Result>ActivateService(int serviceTypeID)
        {
            return await _serviceTypeRepo.ActivateService(serviceTypeID);
        }

        public async Task<Result> DeActivateService(int serviceTypeID)
        {
            return await _serviceTypeRepo.DeActivateService(serviceTypeID);
        }

        public async Task<Result<ServiceTypeDTO>> getServiceInfo(int serviceTypeID,bool isManager)
        {
            var ResultService=await _serviceTypeRepo.getserviceTypeInfo(serviceTypeID);

            if (!ResultService.isSuccsess)
                return ResultService;

            var service = ResultService.value;

            if(!service!.IsActive)
            {
                if (!isManager)
                    return Result<ServiceTypeDTO>.Failure(enErrorType.notfound, "No Active Service Exist with that ID");
            }

            return Result<ServiceTypeDTO>.Success(service);
        }

        public async Task<List<ServiceTypeDTO>>getServicesInfos(bool isManager,bool? isActive)
        {
            if(!isManager)
            return await _serviceTypeRepo.getserviceTypesInfos(true);


            return await _serviceTypeRepo.getserviceTypesInfos(isActive);
                
        }
    }
}

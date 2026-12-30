using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using Microsoft.EntityFrameworkCore;
using ServiceFlow.Application.Common;
using ServiceFlow.Application.DTOs.PersonDTOs;
using ServiceFlow.Application.DTOs.ServiceTypeDTOs;
using ServiceFlow.Application.Models;
using ServiceFlow.Application.ServicesInterfaces;
using ServiceFlow.Infrastructure.Entities;

namespace ServiceFlow.Infrastructure.Repositories
{
    public class ServiceTypeRepository : IServiceTypeRepository
    {
        private readonly ServiceFlowDbContext _context;
        public ServiceTypeRepository(ServiceFlowDbContext serviceFlow) { _context = serviceFlow; }
        

        public async Task<Result<int>> createNewService(MServiceType servicetype)
        {
            ServiceType newServiceEntity = new ServiceType()
            { ServiceType1 = servicetype.serviceType, DefaultDurationMinutes = ((short)servicetype.visitDurationMinutes),
                DefaultVisitFee = servicetype.DefaultVisitFee ,IsActive=servicetype.isActive};

            _context.ServiceTypes.Add(newServiceEntity);

            await _context.SaveChangesAsync();

            return Result<int>.Success(newServiceEntity.ServiceTypeId);


        }


        public async Task<Result> isServiceUnique(string serviceName)
        {
            bool exist = await _context.ServiceTypes.AnyAsync(s => s.ServiceType1 == serviceName.Trim());

            if (exist)
                return Result.Failure(enErrorType.conflict, "this Service Already exist");

            return Result.Success();
        }


        async Task<Result> IServiceTypeRepository.ActivateService(int serviceId)
        {
            int affectedRows = await _context.ServiceTypes.Where(s => s.ServiceTypeId == serviceId)
                .ExecuteUpdateAsync(s => s.SetProperty(t => t.IsActive, true));

            if (affectedRows == 0)
                return Result.Failure(enErrorType.notfound, "No Service Exist with that ID");


            return Result.Success();
        }


        async Task<Result> IServiceTypeRepository.DeActivateService(int serviceId)
        {
            int affectedRows = await _context.ServiceTypes.Where(s => s.ServiceTypeId == serviceId)
                .ExecuteUpdateAsync(s => s.SetProperty(t => t.IsActive, false));

            if (affectedRows == 0)
                return Result.Failure(enErrorType.notfound, "No Service Exist with that ID");


            return Result.Success();
        }

        async Task<Result> IServiceTypeRepository.isServiceUniqueInUpdateCase(int serviceID, string serviceName)
        {
           var exist= await _context.ServiceTypes.AnyAsync(s=>s.ServiceTypeId!=serviceID && s.ServiceType1==serviceName.Trim());

            if (exist)
                return Result.Failure(enErrorType.conflict, "This Service Already exist");

            return Result.Success();
        }

        async Task<Result> IServiceTypeRepository.partialUpdateService(int serviceTypeID,PartialUpdateServiceType updateServiceType)
        {
            var serviceType=await _context.ServiceTypes.FirstOrDefaultAsync(s=>s.ServiceTypeId==serviceTypeID);

            if (serviceType == null)
                return Result.Failure(enErrorType.notfound, "No Service exist with that ID");

            if(!string.IsNullOrWhiteSpace(updateServiceType.serviceType))
                serviceType.ServiceType1 = updateServiceType.serviceType;

            if(updateServiceType.DefaultVisitFee.HasValue)
                serviceType.DefaultVisitFee = updateServiceType.DefaultVisitFee.Value;

            if(updateServiceType.visitDurationMinutes.HasValue)
                serviceType.DefaultDurationMinutes=((short)updateServiceType.visitDurationMinutes.Value);

            await _context.SaveChangesAsync();

            return Result.Success();
            
        }

        async Task<Result> IServiceTypeRepository.updateService(MServiceType servicetype)
        {

            int affectedRows = await _context.ServiceTypes.Where(s => s.ServiceTypeId == servicetype.serviceTypeID)
                .ExecuteUpdateAsync(s => s.SetProperty(t => t.ServiceType1, servicetype.serviceType)
                .SetProperty(t => t.DefaultDurationMinutes, servicetype.visitDurationMinutes).
                SetProperty(t => t.DefaultVisitFee, servicetype.DefaultVisitFee));

            if(affectedRows==0)
                return Result.Failure(enErrorType.notfound,"No service Exist with that ID");

            return Result.Success();
        }

        public async Task<Result<ServiceTypeDTO>> getserviceTypeInfo(int serviceID)
        {

            var serviceType = await _context.ServiceTypes.Where(s => s.ServiceTypeId == serviceID).Select(s => new ServiceTypeDTO
            {
                ServiceTypeId = s.ServiceTypeId,
                ServiceTypeName = s.ServiceType1,
                DefaultDurationMinutes = s.DefaultDurationMinutes,
                DefaultVisitFee = s.DefaultVisitFee,
                IsActive = s.IsActive
            }).FirstOrDefaultAsync();

            if (serviceType == null)
                return Result<ServiceTypeDTO>.Failure(enErrorType.notfound, "No Service exist with that ID");

            return Result<ServiceTypeDTO>.Success(serviceType);
        }

        public async Task<List< ServiceTypeDTO>> getserviceTypesInfos(bool? isActive)
        {
            var Query =  _context.ServiceTypes.Select(s =>
            new ServiceTypeDTO
            {
                ServiceTypeId = s.ServiceTypeId,
                ServiceTypeName = s.ServiceType1,
                DefaultDurationMinutes = s.DefaultDurationMinutes
            ,
                DefaultVisitFee = s.DefaultVisitFee,
                IsActive = s.IsActive
            });

           
            if(isActive.HasValue)
            Query=  Query.Where(s => s.IsActive == isActive);

            return await Query.ToListAsync();
        }
    }
}

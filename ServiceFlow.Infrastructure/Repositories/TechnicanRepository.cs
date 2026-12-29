using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using ServiceFlow.Application.Common;
using ServiceFlow.Application.DTOs.TechnicanDTOs;
using ServiceFlow.Application.Models;
using ServiceFlow.Application.ServicesInterfaces;
using ServiceFlow.Infrastructure.Entities;


namespace ServiceFlow.Infrastructure.Repositories
{

    
    public class TechnicanRepository : ITechnicanRepository
    {
        private readonly ServiceFlowDbContext _context;
        public TechnicanRepository(ServiceFlowDbContext context)
        {
            _context = context;
        }

         public async Task<bool> isTechnicanHasValidSpecializations(ICollection<int> specializations)
        {
            int validCount = await _context.ServiceTypes.CountAsync(s => specializations.Contains(s.ServiceTypeId) && s.IsActive);

            return validCount == specializations.Count;
        }

        public async Task<Result> updateTechnicanSpecializations(int technicanID,List<enSpecializations> specializations)
        {
            List<ServiceType> newSpecializations = await _context.ServiceTypes.Where(s => specializations.Contains((enSpecializations)s.ServiceTypeId)).ToListAsync();


            var technican =await  _context.Users.Include(u => u.ServiceTypes).
                Where(u => u.UserId == technicanID && u.Roles.Any(r => r.RoleId == (int)enRole.Technican)).FirstOrDefaultAsync();

            if (technican == null)
                return Result.Failure(enErrorType.notfound,"no technican exist with that ID");

            technican.ServiceTypes = newSpecializations;

            await _context.SaveChangesAsync();

            return Result.Success();
        }

        async Task<Result> ITechnicanRepository.createTechnican(MTechnican technican)
        {

            Person person = new Person() { FirstName = technican.Person.firstName, Lastname = technican.Person.lastName, PhoneNumber = technican.Person.phoneNumber,
                Email = technican.Person.Email, City = technican.Person.city };

            List<int> useRoles = technican.user.Roles.Select(r =>(int)r ).ToList();

            List<int>specilizations= technican.specializations.Select(s => (int)s ).ToList();

            User user = new User()
            {
                Person=person,
                UserName = technican.user.userName,
                HashedPassword = technican.user.hashedPassword,
                IsActive = technican.user.isActive,
                CreatedAt = technican.user.createdAT,

                Roles = await _context.Roles.Where(r => useRoles.Contains(r.RoleId)).ToListAsync(),
                ServiceTypes = await _context.ServiceTypes.Where(s=>specilizations.Contains(s.ServiceTypeId)).ToListAsync()
            };

          
            _context.Add<Person>(person);
            _context.Add<User>(user);

            await _context.SaveChangesAsync();

            return Result.Success();
        }

       async Task<Result<TechnicanDetailsDTO>> ITechnicanRepository.getTechnicanDetails(int technicanUserID)
        {

            var technican = await _context.Users.Where(u => u.UserId == technicanUserID && u.Roles.Any(r => r.RoleId == (int)enRole.Technican))
                .Select(u => new TechnicanDetailsDTO
                {
                    TechnicianId = u.UserId,
                    FirstName = u.Person.FirstName,
                    LastName = u.Person.Lastname,
                    Email = u.Person.Email
                ,
                    PhoneNumber = u.Person.PhoneNumber,
                    City = u.Person.City,
                    Username = u.UserName,
                    CreatedAt = u.CreatedAt,
                    IsActive = u.IsActive
                ,
                    Specializations = u.ServiceTypes.
                    Select(s => new TechnicanSpecializationsDTO { ServiceTypeId = s.ServiceTypeId, ServiceTypeName = s.ServiceType1 }).ToList()

                ,
                    TotalAppointments = u.AppointmentTechnicans.Count,
                    CompletedAppointments = u.AppointmentTechnicans.Count(a => a.Status == 3),
                    CancelledAppointments = u.AppointmentTechnicans.Count(a => a.Status == 4),
                    ScheduledAppointments = u.AppointmentTechnicans.Count(a => a.Status == 1)
                }

                ).FirstOrDefaultAsync();


            if (technican == null)
                return Result<TechnicanDetailsDTO>.Failure(enErrorType.notfound, "no Technican Exist with that ID");

            return Result<TechnicanDetailsDTO>.Success(technican);

        }

        async Task<Result<TechniciansListDTO>> ITechnicanRepository.getTechniciansList(int pageNumber, int pageSize, bool? isactive, int? serviceTypeID)
        {
            var query = _context.Users.Where(u => u.Roles.Any(r => r.RoleId == (int)enRole.Technican));


            if(isactive.HasValue)
                query=query.Where(u=>u.IsActive==isactive.Value);

            if (serviceTypeID.HasValue)
                query = query.Where(u => u.ServiceTypes.Any(s => s.ServiceTypeId == serviceTypeID.Value));

            int totalCount=await query.CountAsync();
            int totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

            var list=await query.Select(u =>new TechnicanSummaryDTO
            {
                TechnicianId = u.UserId,
                FirstName = u.Person.FirstName,
                LastName = u.Person.Lastname,
                City = u.Person.City,
                Email = u.Person.Email,
                PhoneNumber = u.Person.PhoneNumber,
                CreatedAt = u.CreatedAt,
                IsActive = u.IsActive,
                Specializations =
                u.ServiceTypes.Select(s => new TechnicanSpecializationsDTO { ServiceTypeId = s.ServiceTypeId, ServiceTypeName = s.ServiceType1 }).ToList()
            ,
                ScheduledAppointments = u.AppointmentTechnicans.Count(a => a.Status == 1)
            }
            ).
                OrderBy(u=>u.TechnicianId).Skip((pageNumber-1)*pageSize).Take(pageSize).ToListAsync();

            return Result<TechniciansListDTO>.Success(new TechniciansListDTO
            {
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalPages = totalPages,
                Technicians = list
            });

      
        }

        async Task<Result> ITechnicanRepository.isTechnicanUnique(MTechnican technican)
        {
            if (await Utility.isUserNameExist(technican.user.userName, _context))
                return Result.Failure(enErrorType.conflict, "userName exist");
            if(await Utility.isPhoneNumberExist(technican.Person.phoneNumber,_context))
                return Result.Failure(enErrorType.conflict, "this Phone already exist");

            if (!string.IsNullOrWhiteSpace(technican.Person.Email))
            {
                if(await Utility.isEmailExist(technican.Person.Email, _context))
                return Result.Failure(enErrorType.conflict, "This email already exist");
            }

            return Result.Success();

        }
    }
}

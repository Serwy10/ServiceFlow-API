using Microsoft.EntityFrameworkCore;
using ServiceFlow.Application.Common;
using ServiceFlow.Application.DTOs.ManagerDTOs;
using ServiceFlow.Application.Models;
using ServiceFlow.Application.ServicesInterfaces;
using ServiceFlow.Infrastructure.Entities;

namespace ServiceFlow.Infrastructure.Repositories
{
    public class ManagerRepository : IManagerRepository
    {
        private readonly ServiceFlowDbContext _dbContext;

        public ManagerRepository(ServiceFlowDbContext dbContext)
        {
            _dbContext = dbContext;
        }


        public async Task<Result> isManagerUnique(
            MManager manager)
        {
            if (await Utility.isUserNameExist(
                manager.user.userName, _dbContext))
                return Result.Failure(
                    enErrorType.conflict,
                    "Username already exists.");


            if (await Utility.isPhoneNumberExist(
                manager.Person.phoneNumber, _dbContext))
                return Result.Failure(
                    enErrorType.conflict,
                    "Phone number already exists.");


            if (!string.IsNullOrWhiteSpace(manager.Person.Email))
            {
                if (await Utility.isEmailExist(
                    manager.Person.Email, _dbContext))
                    return Result.Failure(
                        enErrorType.conflict,
                        "Email already exists.");
            }

            return Result.Success();
        }


        public async Task<Result> createManager(
            MManager manager)
        {
            Person person = new Person
            {
                FirstName = manager.Person.firstName,
                Lastname = manager.Person.lastName,
                PhoneNumber = manager.Person.phoneNumber,
                Email = manager.Person.Email,
                City = manager.Person.city
            };


            var role = await _dbContext.Roles
                .SingleAsync(r =>
                    r.RoleId == (int)enRole.Manager);


            User user = new User
            {
                Person = person,
                UserName = manager.user.userName,
                HashedPassword = manager.user.hashedPassword,
                IsActive = manager.user.isActive,
                CreatedAt = manager.user.createdAT,
                Roles = new List<Role> { role }
            };


            _dbContext.Users.Add(user);

            await _dbContext.SaveChangesAsync();

            return Result.Success();
        }


        public async Task<Result<ManagersListDTO>>
            getManagers(
                int pageNumber,
                int pageSize,
                bool? isActive)
        {
            var query = _dbContext.Users
                .Where(u => u.Roles.Any(
                    r => r.RoleId == (int)enRole.Manager));


            if (isActive.HasValue)
                query = query.Where(
                    u => u.IsActive == isActive.Value);


            int totalCount = await query.CountAsync();

            int totalPages =
                (int)Math.Ceiling((double)totalCount / pageSize);


            var managers = await query
                .OrderBy(u => u.UserId)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(u => new ManagerDTO
                {
                    ManagerId = u.UserId,
                    FirstName = u.Person.FirstName,
                    LastName = u.Person.Lastname,
                    PhoneNumber = u.Person.PhoneNumber,
                    Email = u.Person.Email,
                    City = u.Person.City,
                    Username = u.UserName,
                    IsActive = u.IsActive,
                    CreatedAt = u.CreatedAt
                })
                .ToListAsync();


            return Result<ManagersListDTO>.Success(
                new ManagersListDTO
                {
                    Managers = managers,
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    TotalCount = totalCount,
                    TotalPages = totalPages
                });
        }
    }
}
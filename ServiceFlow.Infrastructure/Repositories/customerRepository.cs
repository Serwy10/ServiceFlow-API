using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using ServiceFlow.Application;
using ServiceFlow.Application.Common;
using ServiceFlow.Application.DTOs;
using ServiceFlow.Application.DTOs.CustomerDTOs;
using ServiceFlow.Application.DTOs.PersonDTOs;
using ServiceFlow.Application.Models;
using ServiceFlow.Application.Services;
using ServiceFlow.Application.ServicesInterfaces;
using ServiceFlow.Infrastructure.Entities;

namespace ServiceFlow.Infrastructure.Repositories
{
    public class customerRepository :ICustomerRepository
    {
        private ServiceFlowDbContext _dbContext;
        public customerRepository(ServiceFlowDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        async Task<Result> ICustomerRepository.isCustomerUnique(MCustomer customer,encustType customerType)
        {

            if (customer.person.Email!=null)
            {
                if(await Utility.isEmailExist(customer.person.Email,_dbContext))
                {
                    return Result.Failure(enErrorType.conflict, "Email Already Exist");
                }
            }
            
            if(await Utility.isPhoneNumberExist(customer.person.phoneNumber, _dbContext))
            {
                return Result.Failure(enErrorType.conflict, "Phone Number Already Exist");
            }

            if (customerType==encustType.online)
            {
                if(await Utility.isUserNameExist(customer.user?.userName,_dbContext))
                {
                    return Result.Failure(enErrorType.conflict, "Username Already Exist");
                }
            }
         

       
            return Result.Success();

        }


     
        public async Task<Result<int>> addNewCustomer(MCustomer customer,encustType type)
        {
           Person person=new Person()
           {
               FirstName = customer.person.firstName,
               Lastname = customer.person.lastName,
               PhoneNumber = customer.person.phoneNumber,
               Email = customer.person.Email,
               City = customer.person.city
           };
            _dbContext.People.Add(person);

            Customer newCustomer = new Customer()
            {
                Person = person,
                IsActive = customer.isActive,
                CreatedAt = customer.createdAT
                
            };
            _dbContext.Customers.Add(newCustomer);

            if (type == encustType.online)
            {
                List<int>roles=customer.user?.Roles.Select(r => (int)r).ToList() ?? new List<int>();
                User user = new User()
                {
                    Person= person,
                    UserName = customer.user?.userName,
                    HashedPassword = customer.user?.hashedPassword,
                    IsActive=true
                };

                addUserRoles(user, roles);

                _dbContext.Users.Add(user);

            }

           if(await _dbContext.SaveChangesAsync() > 0)
            {
                return Result<int>.Success(newCustomer.PersonId);
            }
            else
            {
                return Result<int>.Failure(enErrorType.internalServerError, "Failed to add new customer");
            }
        }

        private void addUserRoles(User user, List<int> roles)
        {
            foreach (int id in roles.Distinct())
            {
                var role = new Role { RoleId = id };

                _dbContext.Roles.Attach(role);

                user.Roles.Add(role);
            }

           
        }

     
       

        public async Task<Result<listCustomersSummaryDTO>> getCustomers(int pageNum, int pageSize)

        {

            int numOfCustomers = await _dbContext.Customers.CountAsync();

            int numOfpages = (int)Math.Ceiling((double)numOfCustomers / pageSize);

                        var query = _dbContext.Customers.Join(
                _dbContext.People,
                c => c.PersonId,
                p => p.PersonId,
                (c, p) => new CustomerSummaryDTO
                {
                    CustomerId = c.PersonId,
                    FirstName = p.FirstName,
                    LastName = p.Lastname,
                    PhoneNumber = p.PhoneNumber,
                    Email = p.Email,
                    City = p.City,
                    IsActive = c.IsActive,
                    HasAccount = p.User != null,
                    CreatedAt = c.CreatedAt
                }).OrderBy(e=>e.CustomerId).Skip((pageNum-1)*pageSize).Take(pageSize);

            var list = await query.ToListAsync();

            return  Result<listCustomersSummaryDTO>.Success(new listCustomersSummaryDTO() { customersList=list,pageNumber=pageNum,pagerSize=pageSize,totalCount=numOfCustomers,totalPages=numOfpages});
        }

        public async Task<Result<CustomerDetailsDTO>> getCustomer(int customerID)

        {

            var query = _dbContext.Customers.Where(c => c.PersonId == customerID).
                Select(c => new CustomerDetailsDTO
                {
                    CustomerId = c.PersonId,
                    FirstName = c.Person.FirstName,
                    LastName = c.Person.Lastname,
                    PhoneNumber = c.Person.PhoneNumber,
                    Email = c.Person.Email,
                    City = c.Person.City,
                    IsActive = c.IsActive,
                    CreatedAt = c.CreatedAt
                ,
                    HasAccount = c.Person.User != null,
                    Username = c.Person.User != null
                 ? c.Person.User.UserName
                 : null,

                    IsAccountActive = c.Person.User != null
                 ? c.Person.User.IsActive
                 : (bool?)null
                 ,TotalServiceRequests=c.RequestServices.Count()
                 ,CompletedServiceRequests= c.RequestServices.Count(s => s.Status == 4)
                 ,PendingServiceRequests=c.RequestServices.Count(s=>s.Status==1)

                });


            var customer =await query.FirstOrDefaultAsync();

            if (customer == null)
                return Result<CustomerDetailsDTO>.Failure(enErrorType.notfound, "No customer Exist with That ID");

            return Result<CustomerDetailsDTO>.Success(customer);
        }


       

        public async Task<Result> deActivateCustomer(int customerID)
        {

            var customer =await _dbContext.Customers.Include(c=>c.Person).ThenInclude(p=>p.User).Where(c => c.PersonId == customerID).FirstOrDefaultAsync();

            if (customer is null)
                return Result.Failure(enErrorType.notfound, "No customer exist with that ID");

            customer.IsActive = false;
            customer.Person.User?.IsActive = false;

            await _dbContext.SaveChangesAsync();

            return Result.Success();
        }

        public async Task<Result<int>> getCustomerUserID(int customerID)
        {
            int userID=await _dbContext.Users.Where(u=>u.PersonId == customerID).Select(u=>u.UserId).FirstOrDefaultAsync();

            if (userID == default)
                return Result<int>.Failure(enErrorType.notfound, "No UserAccount exist for that Customer");

            return Result<int>.Success(userID);
        }

       async public Task<Result> ActivateCustomer(int customerID)
        {
            var customer=await _dbContext.Customers.Where(c=>c.PersonId==customerID).Include(c=>c.Person).ThenInclude(p=>p.User).FirstOrDefaultAsync();

            if (customer is null)
                return Result.Failure(enErrorType.notfound, "No customer Exist with that ID");

            customer.IsActive =true;
            customer.Person.User?.IsActive = true;

            await _dbContext.SaveChangesAsync();

            return Result.Success();
        }

    }
}

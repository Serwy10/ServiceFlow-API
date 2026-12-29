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


        public async Task<Result> isPersonUniqueInUpdateCase(MPerson person)
        {

            if (person.Email != null)
            {
                if (await Utility.isEmailExist(person.personID, person.Email, _dbContext))
                {
                    return Result.Failure(enErrorType.conflict, "Email Already Exist");
                }
            }

            if (await Utility.isPhoneNumberExist(person.personID, person.phoneNumber, _dbContext))
            {
                return Result.Failure(enErrorType.conflict, "Phone Number Already Exist");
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

        public async Task<MCustomer?> Find(int customerID)
        {
            var customerEntity =await _dbContext.Customers
                .Include(c => c.Person)
                .ThenInclude(p => p.User)
                    .ThenInclude(u => u.Roles)
                .FirstOrDefaultAsync(c => c.PersonId == customerID);
            if (customerEntity == null)
            {
                return null;
            }
            var mCustomer = new MCustomer(
                new MPerson(
                    customerEntity.Person.FirstName,
                    customerEntity.Person.Lastname,
                    customerEntity.Person.PhoneNumber,
                    customerEntity.Person.Email,
                    customerEntity.Person.City
                ),
                customerEntity.Person.User != null ? new MUser(
                    customerEntity.Person.User.UserName,
                    customerEntity.Person.User.HashedPassword,
                    customerEntity.Person.User.IsActive,
                    customerEntity.Person.User.CreatedAt,
                    customerEntity.Person.User.Roles.Select(r => (enRole)r.RoleId).ToList()
                ) : null
                ,
                customerEntity.IsActive,
                customerEntity.CreatedAt
            );
            return mCustomer;
        }

        async Task<Result> ICustomerRepository.updateCustomerInfo(int personID,PutpersonalInfoDTO customer)
        {

            var exists = await _dbContext.Customers.AnyAsync(p => p.PersonId == personID);
            if(!exists)
            {
                return Result.Failure(enErrorType.notfound, "Customer not found");
            }


            Person person = new Person()
            {
                PersonId = personID
            };

            _dbContext.Attach(person);

            person.FirstName = customer.firstName;
            person.Lastname = customer.lastName;
            person.PhoneNumber = customer.phone;
            person.Email = customer.email;
            person.City = customer.city;



            if (await _dbContext.SaveChangesAsync() > 0)
            {
                return Result.Success();
            }
         
                return Result.Failure(enErrorType.internalServerError, "Failed to update customer information");
            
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


        public async Task<Result> isPersonUniquePartially(PatchpersonalInfoDTO infoDTO)
        {

            if(!string.IsNullOrWhiteSpace(infoDTO.phoneNumber))
            {
                if (await Utility.isPhoneNumberExist(infoDTO.customerID, infoDTO.phoneNumber, _dbContext))
                    return Result.Failure(enErrorType.conflict, "This phone number already exist");
            }

            if (!string.IsNullOrWhiteSpace(infoDTO.Email))
            {
                if (await Utility.isEmailExist(infoDTO.customerID, infoDTO.Email, _dbContext))
                    return Result.Failure(enErrorType.conflict, "This Email already exist");
            }

            return Result.Success();

        }

        public async Task<Result> partialUpdateCustomerInfo(PatchpersonalInfoDTO infoDTO)
        {
            var customer=await _dbContext.Customers.Where(c => c.PersonId == infoDTO.customerID).Include(c => c.Person).FirstOrDefaultAsync();

            if (customer == null)
                return Result.Failure(enErrorType.notfound, "No customer Exist with that ID");


            if (!string.IsNullOrWhiteSpace(infoDTO.firstName))
                customer.Person.FirstName = infoDTO.firstName;

            if (!string.IsNullOrWhiteSpace(infoDTO.lastName))
                customer.Person.Lastname = infoDTO.lastName;

            if (!string.IsNullOrWhiteSpace(infoDTO.phoneNumber))
                customer.Person.PhoneNumber = infoDTO.phoneNumber;

            if (!string.IsNullOrWhiteSpace(infoDTO.Email))
                customer.Person.Email = infoDTO.Email;

            if (!string.IsNullOrWhiteSpace(infoDTO.city))
                customer.Person.City = infoDTO.city;

            await _dbContext.SaveChangesAsync();

            return Result.Success();

        }

        public async Task<Result> deActivateCustomerAccount(int customerID)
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
    }
}

using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using Microsoft.Extensions.Logging.Abstractions;
using ServiceFlow.Application.Common;
using ServiceFlow.Application.DTOs;
using ServiceFlow.Application.DTOs.CustomerDTOs;
using ServiceFlow.Application.DTOs.PersonDTOs;
using ServiceFlow.Application.Models;
using ServiceFlow.Application.ServicesInterfaces;


namespace ServiceFlow.Application.Services
{
    public enum encustType
    {
        online,
        offline
    }
    public class CustomerService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IAuthRepository _authRepository;
        public CustomerService(ICustomerRepository customerRepository,IAuthRepository authRepository)
        {
            _customerRepository = customerRepository;
            _authRepository=authRepository;
        }
        public  Result<string> checkValidData( string phoneNumber, string? email)
        {

            string? normlizedPhone = phoneNumberValidation.NormalizePhoneNumber(phoneNumber);

            if (normlizedPhone == null)
                return Result<string>.Failure(enErrorType.validation, "Invalid Phone Number");
            if(!string.IsNullOrWhiteSpace(email))
            {
                if (!checkEmailValidation.IsValidEmail(email))
                    return Result<string>.Failure(enErrorType.validation, "Invalid EMail");
            }

          

            return Result<string>.Success(normlizedPhone);
           
        }



        public  async Task<Result<int>> addNewCustomerOnline(createOnlineCustomerDTO customer, encustType customerType)
        {
            
          Result<string> validationResult=  checkValidData( customer.phoneNumber, customer.email);
            if(!validationResult.isSuccsess)
                return Result<int>.Failure(validationResult.errorType.Value, validationResult.errorMessage);

            Result passwordResult = passwordUtilites.isvalid(customer.password);
            if (!passwordResult.isSuccsess)
                return Result<int>.Failure(enErrorType.validation, passwordResult.errorMessage);

            string hashedPassword = passwordUtilites.hashPassword(customer.userName, customer.password);
            MCustomer newCustomer = null;

            if (string.IsNullOrWhiteSpace(customer.email))
                customer.email = null;

            if(customerType == encustType.online)
                newCustomer = new MCustomer(new MPerson(customer.firstName, customer.lastname,validationResult.value, customer.email, customer.city),
                new MUser(customer.userName, hashedPassword, true, DateTime.UtcNow, new List<enRole>() {enRole.Customer }),true, DateTime.UtcNow);
            else
                newCustomer = new MCustomer(new MPerson(customer.firstName, customer.lastname, validationResult.value, customer.email, customer.city),
                null, true, DateTime.UtcNow);

            
            Result result =await _customerRepository.isCustomerUnique(newCustomer, customerType);

            if (!result.isSuccsess)
                return Result<int>.Failure(result.errorType.Value, result.errorMessage);


            return await _customerRepository.addNewCustomer(newCustomer, customerType);


        }


        public async Task<Result<int>> addNewCustomerOffline(createOffCustomerDTO customer, encustType customerType)
        {
            Result<string> validationResult = checkValidData(customer.phoneNumber, customer.email);
            if (!validationResult.isSuccsess)
                return Result<int>.Failure(validationResult.errorType.Value, validationResult.errorMessage);

            if (string.IsNullOrWhiteSpace(customer.email))
                customer.email = null;


            MCustomer newCustomer = new MCustomer(new MPerson(customer.firstName, customer.lastname, validationResult.value, customer.email, customer.city),
                null, true, DateTime.UtcNow);

            Result result = await _customerRepository.isCustomerUnique(newCustomer, customerType);

            if (!result.isSuccsess)
                return Result<int>.Failure(result.errorType.Value, result.errorMessage);

            return await _customerRepository.addNewCustomer(newCustomer, customerType);

        }

      
        public async Task<Result<listCustomersSummaryDTO>>getCustomers(int pageNum,int PageSize)
        {
            return await _customerRepository.getCustomers(pageNum,PageSize);
        }

        public async Task<Result<CustomerDetailsDTO>>getCustomer(int customerID)
        {
            return await _customerRepository.getCustomer(customerID);
        }



        public async Task<Result>DeActivateCustomer(int customerID)
        {
           Result result= await _customerRepository.deActivateCustomer(customerID);

            if (!result.isSuccsess)
                return result;

            Result<int>result2=await  _customerRepository.getCustomerUserID(customerID);

            if(result2.isSuccsess)
                await _authRepository.revokeAllRefreshTokens(result2.value);

            return result;
        }


        public async Task<Result>ActivateCustomer(int customerID)
        {
            return await _customerRepository.ActivateCustomer(customerID);
        }
    }

    
}

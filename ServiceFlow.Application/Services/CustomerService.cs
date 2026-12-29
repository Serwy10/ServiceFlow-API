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

        public async Task<Result> updateCustomerInfo(int personID,PutpersonalInfoDTO customer)
        {
            Result<string> validData = checkValidData(customer.phone, customer.email);
            if (!validData.isSuccsess)
                return Result.Failure(validData.errorType.Value, validData.errorMessage);

            customer.phone = validData.value;

            MPerson person = new MPerson(personID,customer.firstName, customer.lastName,customer.phone, customer.email, customer.city);

            Result result = await _customerRepository.isPersonUniqueInUpdateCase(person);
            if (!result.isSuccsess)
                return result;

           
            return await _customerRepository.updateCustomerInfo(personID,customer);


        }

        public async Task<Result<listCustomersSummaryDTO>>getCustomers(int pageNum,int PageSize)
        {
            return await _customerRepository.getCustomers(pageNum,PageSize);
        }

        public async Task<Result<CustomerDetailsDTO>>getCustomer(int customerID)
        {
            return await _customerRepository.getCustomer(customerID);
        }


        public async Task<Result>partialUpdateCustomer(PatchpersonalInfoDTO infoDTO)
        {
            string? normlizedNumber =string.Empty;
            if (infoDTO.phoneNumber is not null)
            {
             normlizedNumber= phoneNumberValidation.NormalizePhoneNumber(infoDTO.phoneNumber);

                if(normlizedNumber is null)
                return Result<string>.Failure(enErrorType.validation, "Invalid Phone Number");

                infoDTO.phoneNumber =normlizedNumber;
            }

           if(infoDTO.Email is not null)
            {
              bool valid=  checkEmailValidation.IsValidEmail(infoDTO.Email);
                if (!valid)
                    return Result.Failure(enErrorType.validation, "Invalid Email");
            }


            Result result =await _customerRepository.isPersonUniquePartially(infoDTO);

            if (!result.isSuccsess)
                return result;

            return await _customerRepository.partialUpdateCustomerInfo(infoDTO);


        }


        public async Task<Result>DeActivateCustomer(int customerID)
        {
           Result result= await _customerRepository.deActivateCustomerAccount(customerID);

            if (!result.isSuccsess)
                return result;

            Result<int>result2=await  _customerRepository.getCustomerUserID(customerID);

            if(result2.isSuccsess)
                await _authRepository.revokeAllRefreshTokens(result2.value);

            return result;
        }
    }

    
}

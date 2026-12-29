using System;
using System.Collections.Generic;
using System.Text;
using ServiceFlow.Application.Common;
using ServiceFlow.Application.DTOs;
using ServiceFlow.Application.DTOs.CustomerDTOs;
using ServiceFlow.Application.DTOs.PersonDTOs;
using ServiceFlow.Application.Models;
using ServiceFlow.Application.Services;

namespace ServiceFlow.Application.ServicesInterfaces
{
    public interface ICustomerRepository
    {
        public Task<Result<int>> addNewCustomer(MCustomer customer, encustType type);

        public  Task<Result> isCustomerUnique(MCustomer customer, encustType customerType);


        public Task<Result> deActivateCustomer(int customerID);
        public Task<Result> ActivateCustomer(int customerID);



        public Task<Result<listCustomersSummaryDTO>> getCustomers(int pageNum,int pageSize);

        public Task<Result<CustomerDetailsDTO>> getCustomer(int customerID);

        public Task<Result<int>>getCustomerUserID(int customerID);

    }
}

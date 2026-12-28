using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceFlow.Application.DTOs.CustomerDTOs
{
    public class listCustomersSummaryDTO
    {
        public List<CustomerSummaryDTO> customersList { get; set; }
      public int pageNumber { get; set; }
      public int pagerSize { get; set; }
      public int totalCount { get; set; }
      public int totalPages { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ServiceFlow.Application.DTOs
{
    public class PatchpersonalInfoDTO
    {
      
        public int customerID { get; set; }
      
        public string? firstName { get; set; } = null!;
     
        public string? lastName { get; set; } = null!;
   
        public string? phoneNumber { get; set; } = null!;
        public string? Email { get; set; }

       
        public string? city { get; set; }
    }
}

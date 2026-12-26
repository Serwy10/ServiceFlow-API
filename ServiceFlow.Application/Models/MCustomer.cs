using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceFlow.Application.Models
{
   public class MCustomer
    {

        public MPerson person { get; set; } = null!;
       public int customerID { get; set; }

        public MUser? user { get; set; }
        public bool isActive { get; set; }
        public DateTime createdAT { get; set; }


        public MCustomer(MPerson person,MUser? user, bool isActive, DateTime createdAT)
        {
            this.person = person;
            this.user = user;
            this.isActive = isActive;
            this.createdAT = createdAT;
        }
    }
  
}

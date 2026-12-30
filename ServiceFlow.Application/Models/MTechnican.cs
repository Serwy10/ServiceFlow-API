using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceFlow.Application.Models
{
    
    public class MTechnican
    {
        public MUser user { get; set; } = null!;
        public MPerson Person { get; set; } = null!;
        public List<int> specializations { get; set; } = null!;


        public MTechnican(MPerson person,MUser user,List<int>specializations)
        {
            Person = person;
            this.user = user;
            this.specializations = specializations;
        }
       
    }
}

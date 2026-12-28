using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceFlow.Application.Models
{
    public enum enSpecializations {washingMachine=1, Refrigerator, Dishwasher, AirConditioner , Oven}
    public class MTechnican
    {
        public MUser user { get; set; } = null!;
        public MPerson Person { get; set; } = null!;
        public ICollection<enSpecializations> specializations { get; set; } = null!;


        public MTechnican(MPerson person,MUser user,List<enSpecializations>specializations)
        {
            Person = person;
            this.user = user;
            this.specializations = specializations;
        }
       
    }
}

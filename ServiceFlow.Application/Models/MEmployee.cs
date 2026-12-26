using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceFlow.Application.Models
{
    public class MEmployee
    {
        public MPerson Person { get; set; } = null!;
        public MUser user { get; set; } = null!;
    }
}

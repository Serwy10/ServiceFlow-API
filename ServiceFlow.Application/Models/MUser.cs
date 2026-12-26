using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceFlow.Application.Models
{

    public enum enRole {Customer=1,Employee=2,Technican=3, Manager = 4 }
    public class MUser
    {
        public int userID { get; set; }
        public string userName { get; set; } = null!;
        public string hashedPassword { get; set; } = null!;
        public bool isActive { get; set; }

        public DateTime createdAT { get; set; }

        public ICollection<enRole> Roles { get; set; }

        public int personID { get; set; }

        public MUser(string userName, string password, bool isActive, DateTime createdAt, List<enRole> roles)
        {
            this.userName = userName;
            this.hashedPassword = password;
            this.isActive = isActive;
            this.createdAT = createdAt;
            this.Roles = roles;
        }
        public MUser(int userID,string userName, string password, bool isActive, DateTime createdAt, List<enRole> roles,int personID)
        {
            this.userID = userID;
            this.userName = userName;
            this.hashedPassword = password;
            this.isActive = isActive;
            this.createdAT = createdAt;
            this.Roles = roles;
            this.personID = personID;
        }

    }
}

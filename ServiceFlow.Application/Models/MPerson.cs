using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceFlow.Application.Models
{
    public class MPerson
    {
        public int personID { get; set; }
        public string firstName { get; set; } = null!;
        public string lastName { get; set; } = null!;

        public string phoneNumber { get; set; } = null!;
        public string? Email { get; set; } = null;

        public string city { get; set; } = null!;


        public MPerson(string firstname, string lastName, string phoneNumber, string? email, string city)
        {
            this.firstName = firstname;
            this.lastName = lastName;
            this.phoneNumber = phoneNumber;
            this.Email = email;
            this.city = city;

        }

        public MPerson(int personID,string firstname, string lastName, string phoneNumber, string? email, string city)
        {
            this.personID = personID;
            this.firstName = firstname;
            this.lastName = lastName;
            this.phoneNumber = phoneNumber;
            this.Email = email;
            this.city = city;

        }






    }
}

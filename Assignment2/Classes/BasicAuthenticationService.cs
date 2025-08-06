using Assignment2.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment2.Classes
{

    internal class BasicAuthenticationService : IAuthenticationService ,IComparable<BasicAuthenticationService>
    {


        public string Username { get; set; }
        public string? Password { get; set; }
        public bool Role { get; set; }


        public BasicAuthenticationService()
        {
            
        }


        public BasicAuthenticationService(string username, string password, bool role)
        {
            Username = username;
            Password = password;
            Role = role;
        }




        public void AuthorizeUser()
        {
            Console.WriteLine("Hello AuthorizeUser (1) in Class BasicAuthenticationService");
        }

        public void AuthenticateUser()
        {
            Console.WriteLine("Hello AuthenticateUser (2) in Class BasicAuthenticationService");
        }


        public int CompareTo(BasicAuthenticationService? other)
        {
            if (other == null) 
            
                return 1;
            

            else

                return this.Username.CompareTo(other.Username);


        }


    }
}

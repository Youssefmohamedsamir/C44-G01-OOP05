using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment2.Interfaces
{
    internal interface IAuthenticationService
    {
        public void AuthorizeUser();
        public void AuthenticateUser();

    }
}

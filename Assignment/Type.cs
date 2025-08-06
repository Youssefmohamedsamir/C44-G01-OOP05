using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo
{
    internal class Type :  IType //implement
    {

        public int MyProperty { get; set; }


        public void MyMethod()
        {
            Console.WriteLine("This is a method implementation in the Type class.");
        }









    }
}

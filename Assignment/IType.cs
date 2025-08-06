using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo
{
    internal interface IType
    {
        // signature For Property

        public int MyProperty { get; set; }

        //signature For Method

        public void MyMethod();

        //Deafault implemented method [ C# 8.0 ]
        public void MyDefaultMethod()
        {
            Console.WriteLine("This is a default method implementation in the interface.");
        }






    }
}

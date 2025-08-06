using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.Binding
{
    internal class Type_B : Type_A
    {
        public int B { get; set; }

        public Type_B(int a , int b) : base(a)
        {
            B = b;
        }

        public new void myFun01()
        {
            Console.WriteLine("I am Type B [Child]");
        }

        public override void myFun02()
        {
            Console.WriteLine($"Type B : B is {B} and A is : {A}");
        }



    }
}

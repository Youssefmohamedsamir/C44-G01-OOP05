using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.Binding
{
    internal class Type_C :Type_B
    {
        public int C { get; set; }

        public Type_C(int a, int b, int c) : base(a, b)
        {
            C = c;
        }
        public new void myFun01()
        {
            Console.WriteLine("I am Type C [Grand Child of A]");
        }
        public override void myFun02()
        {
            Console.WriteLine($"Type_C : A = {A} , B = {B} , C = {C}");
        }
















    }
}

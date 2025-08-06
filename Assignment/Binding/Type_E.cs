using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.Binding
{
    internal class Type_E :Type_D
    {
        public int E { get; set; }

        public Type_E(int a , int b , int c , int d , int e):base(a , b , c, d)
        {
            E = e;
        }

        public override void myFun02()
        {
            Console.WriteLine($"Type_D : A = {A} , B = {B} , C = {C} , D = {D} E = {E}");
        }
    }
}

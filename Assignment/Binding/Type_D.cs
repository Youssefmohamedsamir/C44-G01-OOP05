using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.Binding
{
    internal class Type_D : Type_C
    {
        public int D { get; set; }

        public Type_D( int a , int b , int c ,int d ):base(a , b , c) 
        {
            D = d;
        }

        public new void myFun01()
        {
            Console.WriteLine("I am Type D [Child of Grand Child]");
        }

        public new virtual void myFun02()
        {
            Console.WriteLine($"Type_D : A = {A} , B = {B} , C = {C} , D = {D}");
        }





    }
}

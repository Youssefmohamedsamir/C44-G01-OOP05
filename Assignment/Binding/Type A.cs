using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment.Binding
{
    internal class Type_A
    {
        public int A { get; set; }
        public Type_A(int a)
        {
            A = a;
        }
        // static polymorphic method
        public void myFun01()
        {
            Console.WriteLine("I am type A Base");
        }
        //dynamic polymorphic method
        public virtual void myFun02()
        {
            Console.WriteLine($" Type A : A = {A} ");
        }









    }
}

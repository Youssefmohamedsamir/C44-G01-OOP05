using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Interface_Example2
{
    internal class Car : Vechicle, IMoveOnGround
    {
        public void Backward()
        {
            Console.WriteLine("Move Car Backword");
        }

        public void Forward()
        {
            Console.WriteLine("Move Car Forword");
        }

        public void Left()
        {
            Console.WriteLine("Move Car Left");
        }

        public void Right()
        {
            Console.WriteLine("Move Car Right");
        }
    }
}

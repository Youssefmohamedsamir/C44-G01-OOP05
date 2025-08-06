using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Interface_Example2
{
    internal class Airplan : Vechicle, IMoveOnGround, IMoveOnAir
    {
        //Implement implicitly
        void IMoveOnGround.Backward()
        {
            Console.WriteLine("Air plain Move Backword on Ground ");
        }

        void IMoveOnAir.Backward()
        {
            Console.WriteLine("Air plain Move Backword on Air ");
        }
        void IMoveOnGround.Forward()
        {
            Console.WriteLine("Air plain Move Forword ");
        }

        void IMoveOnAir.Forward()
        {
            Console.WriteLine("Air plain Move Forword ");
        }

        void IMoveOnGround.Left()
        {
            Console.WriteLine("Move Car Left");
        }

        void IMoveOnAir.Left()
        {
            Console.WriteLine("Move Car Left");
        }

        void IMoveOnGround.Right()
        {
            Console.WriteLine("Move Car Right");
        }

        void IMoveOnAir.Right()
        {
            Console.WriteLine("Move Car Right");
        }
    }
}

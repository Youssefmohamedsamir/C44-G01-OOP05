using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment2.Interfaces
{
    internal class ICircle : IShape
    {
        public int Area { get ; set ; }

        public void DisplayShapeInfo()
        {
            Console.WriteLine("Hello Shape {Circle}");
        }
    }
}

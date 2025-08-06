using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.internal_interface
{
    class TypeB : ISeriese
    {
        public int Current { get ; set ; }

        public void GetNext()
        {
            Current += 3;
        }
    }
}

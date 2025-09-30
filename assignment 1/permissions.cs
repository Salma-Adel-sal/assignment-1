using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_1
{
    [Flags]
    internal enum permissions
    {
        read = 1, write = 2,
        delete = 4 , execute= 8,
    }
}

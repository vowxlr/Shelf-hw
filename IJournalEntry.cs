using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace _250326_hw
{
    internal interface IJournalEntry
    {
        string ToLogLine();
        string ToScreenLine();
    }
}

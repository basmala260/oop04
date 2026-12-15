using oop4;
using System;
using System.Collections.Generic;
using System.Text;

namespace oop04
{
    internal class PriorityInternationalShipment : InternationalShipment
    {
        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine("overrided");
        }
    }
}

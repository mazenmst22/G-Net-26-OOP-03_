using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_26_OOP_03
{
    public sealed class Projector
    {
        public bool IsOn { get; private set; }

        public void Start()
        {
            IsOn = true;
            Console.WriteLine("Projector started.");
        }

        public void Stop()
        {
            IsOn = false;
            Console.WriteLine("Projector stopped.");
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Симулятор_простого_рестарана_2
{
    internal class EggOrder:Order
    {
        public EggOrder(int quantity) : base(quantity)
        {

        }

        public void Crack()
        {

        }

        public void DiscardShell()
        {

        }

        public override void Cook()
        {
            Crack();
            DiscardShell();
            SubtractQuantity(quantity);
        }
    }
}

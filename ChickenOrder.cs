using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Симулятор_простого_рестарана_2
{
    internal class ChickenOrder:Order
    {
        public ChickenOrder(int quantity) :base(quantity)
        {

        }

        public void CutUp()
        {

        }
        public override void Cook()
        {
            CutUp();
            SubtractQuantity(quantity);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Симулятор_простого_рестарана_2
{
    internal class Order
    {
        protected int quantity;

        public Order(int quantity)
        {
            this.quantity = quantity;
        }

        public int GetQuantity()
        {
            return quantity;
        }

        public virtual void Cook()
        {

        }

        public void SubtractQuantity(int a)
        {
            quantity -= a;
            if (quantity < 0)
            {
                quantity = 0;
            }
        }
    }
}

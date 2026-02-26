using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Симулятор_простого_рестарана_2
{
    internal class EmployeeCook
    {
        private ChickenOrder chicken;
        private EggOrder egg;

        public void SubmitChicken(int Kolichestvo)
        {
            if (Kolichestvo > 0)
            {
                chicken = new ChickenOrder(Kolichestvo);
            }
        }
        public void PrepareChicken()
        {
            if(chicken != null)
            {
                chicken.Cook();
            }
        }
        public void SubmitEgg(int Kolichestvo)
        {
            if (Kolichestvo > 0)
            {
                egg=new EggOrder(Kolichestvo);
            }
        }
        public void PrepareEgg()
        {
           if(egg != null)
            {
                egg.Cook();
            }
        }

    }
}

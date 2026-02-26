using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Симулятор_простого_рестарана_2
{
    internal class EmployeeServer
    {
        MenuRestarana[][] Menu;
        private int KolichestvoKlientov;
        private EmployeeCook employeeCook;

        public EmployeeServer(EmployeeCook cook)
        {
            employeeCook = cook;
            Menu = new MenuRestarana[8][];
            KolichestvoKlientov = 0;
        }

        public void PrinimaemZakazOtKlienta(int chicken, int egg, MenuRestarana napitok)
        {
            if (KolichestvoKlientov >= 8)
            {
                throw new Exception("Stol polniy!");
            }

            int KolichestvoZakaz = chicken + egg + 1;
            MenuRestarana[] zakaz = new MenuRestarana[KolichestvoZakaz];

            int a = 0;

            for(int i=0; i<chicken; i++)
            {
                zakaz[a++] = MenuRestarana.Chicken;
            }
            for(int i=0; i<egg; i++)
            {
                zakaz[a++]= MenuRestarana.Egg;
            }
            zakaz[a] = napitok;

            Menu[KolichestvoKlientov] = zakaz;

            KolichestvoKlientov++;
        }

        public void OtpravitPovaru()
        {
            int chicken = 0;
            int egg = 0;

            for(int i=0; i<KolichestvoKlientov; i++)
            {
                foreach(MenuRestarana j in Menu[i])
                {
                    if(j == MenuRestarana.Chicken)
                    {
                        chicken++;
                    }
                    if(j== MenuRestarana.Egg)
                    {
                        egg++;
                    }
                }
            }

            employeeCook.SubmitChicken(chicken);
            employeeCook.SubmitEgg(egg);

            employeeCook.PrepareEgg();
            employeeCook.PrepareChicken();
        }

        public string RazdaemKlientu()
        {
            string result = "";

            for(int i=0; i<KolichestvoKlientov; i++)
            {
                int chicken = 0;
                int egg = 0;
                MenuRestarana napitok = MenuRestarana.NoDrink;

                foreach(MenuRestarana j in Menu[i])
                {
                    if (j == MenuRestarana.Chicken)
                    {
                        chicken++;
                    }
                    else if (j == MenuRestarana.Egg)
                    {
                        egg++;
                    }
                    else
                    {
                        napitok = j;
                    }
                }
                result += $"Klient{i + 1}: {chicken} Chicken, {egg} Egg, Napitok: {napitok}\n";
            }
            OchistitStol();
            return result;

        }

        public void OchistitStol()
        {
            Menu = new MenuRestarana[8][];
            KolichestvoKlientov = 0;
        }

       
      
    }
}

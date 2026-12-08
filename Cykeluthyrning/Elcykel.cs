using System;
using System.Collections.Generic;
using System.Text;

namespace Cykeluthyrning
{
    internal class Elcykel : Fordon
    {
        public int Batteriniva { get; set; }

        public Elcykel(int nummer, int startBatteriniva) : base(nummer, 70m)
        {
            if(startBatteriniva > 100)
            {
                startBatteriniva = 100;
            }
            
            if (startBatteriniva < 0)
            {
                startBatteriniva = 0;
            }

            Batteriniva = startBatteriniva;
        }

        public void BatteriAnvand(int timmar)
        {

            Batteriniva -= (10 * timmar);
            if (Batteriniva < 0)
            {  
                Batteriniva = 0; 
            }
               
        }

        public void Ladda()
        {
            Batteriniva = 100;
        }
    }
}


using System;
using System.Collections.Generic;
using System.Text;

namespace Cykeluthyrning
{
    internal class HyraUt
    {
        public KundInfo Kundinfo {  get; set; }
        public Fordon Fordon { get; set; }
        public int AntalTimmar {  get; set; }
        
        public HyraUt(KundInfo kundinfo, Fordon fordon, int antalTimmar)
        {
            Kundinfo = kundinfo;
            Fordon = fordon;
            AntalTimmar = antalTimmar;
         
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Cykeluthyrning
{
    internal abstract class Fordon
    {
        public int Nummer { get; set; }
        public decimal Timpris { get; set; }
        public bool ArUthyrd { get; set; }

        public string Typ => GetType().Name;

        protected Fordon(int nummer, decimal timpris)
        {
            Nummer = nummer;
            Timpris = timpris;
            ArUthyrd = false;
        }
    }
}



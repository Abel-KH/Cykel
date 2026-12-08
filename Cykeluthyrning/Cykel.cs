using System;
using System.Collections.Generic;
using System.Text;

namespace Cykeluthyrning
{
    internal class Cykel : Fordon
    {
        public Cykel(int nummer) : base(nummer, 40m) { }
    }
}


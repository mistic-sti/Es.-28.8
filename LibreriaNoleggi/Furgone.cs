using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibreriaNoleggi
{
    public class Furgone : Veicolo
    {
        public double CapacitaCarico { get; set; }

        public override string ToString()
        {
            return base.ToString() + $" Capacità di Carico: {CapacitaCarico:0.00}Kg";
        }
    }
}

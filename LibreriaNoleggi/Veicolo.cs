using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibreriaNoleggi
{
    public abstract class Veicolo
    {
        public string Targa { get; set; }
        public string Modello { get; set; }
        public double TariffaGiornaliera { get; set; }

        public override string ToString()
        {
            return $"Targa: {Targa} Modello: {Modello} Tariffa Giornaliera: {TariffaGiornaliera:0.00}€";
        }
    }
}

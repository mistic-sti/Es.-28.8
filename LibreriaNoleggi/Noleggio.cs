using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibreriaNoleggi
{
    public class Noleggio
    {
        public int Id { get; set; }
        public DateTime DataInizio { get; set; }
        public int NumeroGiorni { get; set; }
        public Cliente ClienteNoleggio { get; set; }
        public Veicolo VeicoloNoleggiato { get; set; }

        public override string ToString()
        {
            return $"Id: {Id} Data Inizio: {DataInizio} Numero Giorni: {NumeroGiorni} Costo: {Costo():0.00}€\n" +
                   $"Cliente: {ClienteNoleggio}\n" +
                   $"Veicolo: {VeicoloNoleggiato}";
        }

        public double Costo()
        {
            return VeicoloNoleggiato.TariffaGiornaliera * NumeroGiorni;
        }
    }
}

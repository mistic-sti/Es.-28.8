using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibreriaNoleggi
{
    public class Cliente
    {
        public string CodiceFiscale { get; set; }
        public string Nome { get; set; }
        public string Cognome { get; set; }

        public override string ToString()
        {
            return $"Codice Fiscale: {CodiceFiscale} Nome: {Nome} Cognome: {Cognome}";
        }
    }
}

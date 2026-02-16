using LibreriaNoleggi;

var noleggi = new List<Noleggio>();

bool scelta = false;
while (!scelta)
{
    Console.WriteLine("--- MENU' PRINCIPALE ---:");
    Console.WriteLine("1 Aggiungi un Noleggio");
    Console.WriteLine("2 Visualizza Noleggi");
    Console.WriteLine("3 Visualizza Dettagli Noleggio");
    Console.WriteLine("4 Calcola Totale Noleggi");
    Console.WriteLine("0 Esci dal programma");

    Console.WriteLine("Inserisci la tua scelta:");
    string sceltaInput = Console.ReadLine();

    switch (sceltaInput)
    {
        case "1":
            AggiungiVeicolo();
            break;
        case "2":
            VisualizzaNoleggi();
            break;
        case "3":
            VisualizzaDettagliNoleggio();
            break;
        case "4":
            CalcolaTotaleNoleggi();
            break;
        case "0":
            Console.WriteLine("Arrivederci!");
            break;
        default:
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("ERRORE: Il comando inserito non è stato riconosciuto");
            Console.ResetColor();
            break;
    }
}

void AggiungiVeicolo()
{
    Console.WriteLine("Inserisci il nuovo veicolo");
    Console.WriteLine("Inserisci la targa");
    string targa = Console.ReadLine();
    Console.WriteLine("Inserisci il modello");
    string modello = Console.ReadLine();
    Console.WriteLine("Inserisci la tariffa giornaliera");
    double tariffaGiornaliera;

    while (!double.TryParse(Console.ReadLine(), out tariffaGiornaliera))
    {
        Console.BackgroundColor = ConsoleColor.Red;
        Console.WriteLine("ERRORE: L'input inserito non è un numero");
        Console.ResetColor();
    }

    Console.WriteLine("Il veicolo è un furgone [F] o un automobile [A]?");
    string tipoVeicolo = Console.ReadLine();

    if (tipoVeicolo.ToUpper() == "F")
    {
        Console.WriteLine("Inserisci la capacità di carico del furgone");
        double capacitaCarico;
        while (!double.TryParse(Console.ReadLine(), out capacitaCarico))
        {
            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine("ERRORE: L'input inserito non è un numero");
            Console.ResetColor();
        }
        noleggi.Add(new Noleggio
        {
            Id = noleggi.Count + 1,
            DataInizio = DateTime.Now,
            NumeroGiorni = 1,
            ClienteNoleggio = new Cliente { CodiceFiscale = "AAAAAA00A00A000A", Nome = "Mario", Cognome = "Rossi" },
            VeicoloNoleggiato = new Furgone { Targa = targa, Modello = modello, TariffaGiornaliera = tariffaGiornaliera, CapacitaCarico = capacitaCarico }
        });
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Furgone aggiunto con successo");
        Console.ResetColor();
    }
    else if (tipoVeicolo.ToUpper() == "A")
    {
        Console.WriteLine("Inserisci i posti a sedere dell'automobile");
        int numeroPosti;
        while (!int.TryParse(Console.ReadLine(), out numeroPosti))
        {
            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine("ERRORE: L'input inserito non è un numero");
            Console.ResetColor();
        }
        noleggi.Add(new Noleggio
        {
            Id = noleggi.Count + 1,
            DataInizio = DateTime.Now,
            NumeroGiorni = 1,
            ClienteNoleggio = new Cliente { CodiceFiscale = "AAAAAA00A00A000A", Nome = "Luca", Cognome = "Campisi" },
            VeicoloNoleggiato = new Automobile { Targa = targa, Modello = modello, TariffaGiornaliera = tariffaGiornaliera, NumeroPosti = numeroPosti }
        });
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Automobile aggiunta con successo");
        Console.ResetColor();
    }
    else
    {
        Console.BackgroundColor = ConsoleColor.Red;
        Console.WriteLine("ERRORE: Il tipo di veicolo inserito non è valido");
        Console.ResetColor();
    }
}

void VisualizzaNoleggi()
{
    if (noleggi.Count == 0)
    {
        Console.WriteLine("Non ci sono noleggi da visualizzare");
        return;
    }

    foreach (var noleggio in noleggi)
    {
        Console.WriteLine($"Codice Fiscale Cliente:{noleggio.ClienteNoleggio.CodiceFiscale}\nVeicolo:{noleggio.VeicoloNoleggiato}\n");
    }
    Console.WriteLine();
}

void VisualizzaDettagliNoleggio()
{
    if (noleggi.Count == 0)
    {
        Console.WriteLine("Non ci sono noleggi da visualizzare");
        return;
    }

    Console.WriteLine("Inserisci l'Id del Noleggio");
    int cercaId;
    while (!int.TryParse(Console.ReadLine(), out cercaId))
    {
        Console.BackgroundColor = ConsoleColor.Red;
        Console.WriteLine("ERRORE: L'input inserito non è un numero");
        Console.ResetColor();
    }

    foreach (var noleggio in noleggi)
    {
        if (noleggio.Id == cercaId)
        {
            Console.WriteLine(noleggio);
            return;
        }
    }

    Console.WriteLine("Non esiste nessun Noleggio con l'Id inserito");
}

void CalcolaTotaleNoleggi()
{
    if (noleggi.Count == 0)
    {
        Console.WriteLine("Non ci sono noleggi da visualizzare");
        return;
    }

    Console.WriteLine("Come vuoi cercare i Noleggi?");
    Console.WriteLine("1) Per Targa");
    Console.WriteLine("2) Per Codice Fiscale");
    Console.WriteLine("3) Per Veicolo");
    Console.WriteLine("0) Torna al Menù Principale");

    string sceltaMetodoRicerca = Console.ReadLine();
    bool sceltaValida = false;
    while (!sceltaValida)
    {
        switch (sceltaMetodoRicerca)
        {
            case "1":
                Console.WriteLine("Inserisci la targa del veicolo");
                string cercaTarga = Console.ReadLine();

                double totaleCercaTarga = 0;
                bool esisteVeicoloConTargaInput = false;
                foreach (var noleggio in noleggi)
                {
                    if (cercaTarga == noleggio.VeicoloNoleggiato.Targa)
                    {
                        totaleCercaTarga += noleggio.Costo();
                        esisteVeicoloConTargaInput = true;
                    }
                }

                if (!esisteVeicoloConTargaInput)
                {
                    Console.WriteLine("Non esiste un veicolo con quella targa");
                    return;
                }
                Console.WriteLine("Il totale da pagare è {0:0.00}€", totaleCercaTarga);
                break;
            case "2":
                Console.WriteLine("Inserisci il Codice Fiscale");
                string cercaCodiceFiscale = Console.ReadLine();

                double totaleCercaCodice = 0;
                bool esisteVeicoloConCodiceInput = false;
                foreach (var noleggio in noleggi)
                {
                    if (cercaCodiceFiscale == noleggio.VeicoloNoleggiato.Targa)
                    {
                        totaleCercaCodice += noleggio.Costo();
                        esisteVeicoloConCodiceInput = true;
                    }
                }

                if (!esisteVeicoloConCodiceInput)
                {
                    Console.WriteLine("Non esiste un veicolo con quella targa");
                    return;
                }
                Console.WriteLine("Il totale da pagare è {0:0.00}€", totaleCercaCodice);
                return;
            case "3":
                throw new NotImplementedException();
            case "0":
                break;
            default:
                Console.WriteLine("ERRORE: L'input non corrisponde ad una scelta proposta");
                break;
        }
    }
}
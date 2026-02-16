namespace LibreriaNoleggi;

public class Automobile : Veicolo
{
    public int NumeroPosti { get; set; }

    public override string ToString()
    {
        return base.ToString() + $" Numero Posti: {NumeroPosti}";
    }
}
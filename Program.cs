using System;

class Program
{
    static void Main(string[] args)
    {
        BankKonto konto = new BankKonto("Jan Kowalski", 1000.0);
        konto.WyswietlSaldo();
        konto.Wplata(500.0);
        konto.Wyplata(300.0);
        konto.Wyplata(2000.0);
        konto.WyswietlSaldo();
    }
}

class BankKonto
{
    public string Wlasciciel { get; private set; }
    public double Saldo { get; private set; }

    public BankKonto(string wlasciciel, double saldoPoczatkowe)
    {
        Wlasciciel = wlasciciel;
        Saldo = saldoPoczatkowe;
    }

    public void Wplata(double kwota)
    {
        if (kwota > 0)
        {
            Saldo += kwota;
            Console.WriteLine("Wpłacono: " + kwota +  "zł." + "Aktualne saldo: " + Saldo + "zł.");
        }
        else
        {
            Console.WriteLine("Kwota wpłaty musi być większa od 0.");
        }
    }

    public void Wyplata(double kwota)
    {
        if (kwota <= 0)
        {
            Console.WriteLine("Kwota wypłaty musi być większa od 0.");
        }
        else if (kwota <= Saldo)
        {
            Saldo -= kwota;
            Console.WriteLine($"Wypłacono: " + kwota + " zł. Pozostałe saldo: " + Saldo + "zł.");
        }
        else
        {
            Console.WriteLine("Błąd: Brak wystarczających środków na koncie do wypłaty" + kwota + " zł.");
        }
    }

    public void WyswietlSaldo()
    {
        Console.WriteLine("Właściciel: " + Wlasciciel + " Aktualne saldo: " + Saldo + "zł.");
    }
}

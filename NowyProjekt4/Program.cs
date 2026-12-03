using System;
using System.Runtime.CompilerServices;

class KontoBankowe
{
    public string nazwaBanku = "Bank ABC";
    protected string typKonta = "osobiste";
    internal string nazwaOddzialu = "WA01";
    private string wlasciciel;
    protected decimal saldo;
    private string numerKonta;
    private HistoriaOperacji historia;

    public KontoBankowe(string wlasciciel, decimal saldoPoczatkowe, string numerKonta)
    {
        this.wlasciciel = wlasciciel;
        saldo = saldoPoczatkowe >= 0 ? saldoPoczatkowe : 0;
        this.numerKonta = numerKonta;

        historia = new HistoriaOperacji();
    }
    public void PokazInformacje()
    {
        Console.WriteLine($"Bank: {nazwaBanku} | Numer konta: {numerKonta}");
        Console.WriteLine($"Właściciel: {wlasciciel} | Aktualne saldo: {saldo} zł | Typ konta: {typKonta}");
    }
    public void CzyStacMnie(decimal kwota)
    {
        if (kwota < 0)
        {
            Console.WriteLine($"Podana kwota musi być dodatnia");
        }
        else
            Console.WriteLine((kwota > saldo) ? false : true);
    }

    public void Wplac(decimal kwota)
    {
        if (kwota <= 0)
        {
            Console.WriteLine("Nieprawidłowa kwota");
            return;
        }
        saldo += kwota;
        historia.DodajOperacje($"Wpłata: +{kwota} zł");
        Console.WriteLine($"Wplacono: {kwota} zł");
    }
    public void Wyplac(decimal kwota)
    {
        if (kwota <= 0 || kwota > saldo)
        {
            Console.WriteLine("Nie można wyplacic tej kwoty");
            return;
        }
        saldo -= kwota;
        historia.DodajOperacje($"Wypłata: -{kwota} zł");
        Console.WriteLine($"Wyplacono: {kwota} zł");
    }
    public virtual void PokazTyp()
    {
        Console.WriteLine("konto standardowe");
    }
    public void Przelew(KontoBankowe odbiorca, decimal kwota)
    {
        if (odbiorca == null)
        {
            Console.WriteLine($"Nieprawidłowy odbiorca");
            return;
        }

        if (ReferenceEquals(this, odbiorca))
        {
            Console.WriteLine($"Nie można wykonać przelewu na własne konto");
            return;
        }

        if (kwota <= 0 || kwota > saldo)
        {
            Console.WriteLine($"Nieprawidłowa kwota lub brak środków");
            return;
        }

        saldo -= kwota;
        odbiorca.saldo += kwota;

        historia.DodajOperacje($"Przelew wychodzący do {odbiorca.wlasciciel}: -{kwota} zł");
        odbiorca.historia.DodajOperacje($"Przelew przychodzący od {wlasciciel}: +{kwota} zł");
        Console.WriteLine($"Przelew zakończony powodzeniem!");
    }
    public string PobierzNumerKonta()
    {
        return numerKonta;
    }
    public decimal PobierzSaldo()
    {
        return saldo;
    }
    public HistoriaOperacji PobierzHistorie()
    {
        return historia;
    }
}

class KontoOszczednosciowe : KontoBankowe
{
    private decimal oprocentowanie;
    public decimal Oprocentowanie
    {
        get { return oprocentowanie; }
        set
        {
            if (value >= 0)
                oprocentowanie = value;
            else
                throw new ArgumentException("Oprocentowanie nie może być ujemne!");
        }
    }
    public KontoOszczednosciowe(
    string wlasciciel, decimal saldoPoczatkowe, string numerKonta, decimal oprocentowanie) 
    : base(wlasciciel, saldoPoczatkowe, numerKonta) { Oprocentowanie = oprocentowanie; }
    public override void PokazTyp()
    {
        Console.WriteLine("konto oszczednosciowe");
    }
    public void PokazSaldoOszczednosci()
    {
        Console.WriteLine($"oszczednosci: {saldo} PLN");
    }
    public void NaliczOdsetki()
    {
        decimal odsetki = PobierzSaldo() * oprocentowanie / 100;

        if (odsetki > 0)
        {
            Wplac(odsetki);

            PobierzHistorie().DodajOperacje($"Naliczono odsetki: {odsetki} zł");

            Console.WriteLine(
                $"Naliczono odsetki: {odsetki} zł");
        }
    }
}

class KontoFirmowe : KontoBankowe
{
    private string nazwaFirmy;
    private string nip;

    public KontoFirmowe(string wlasciciel, decimal saldoPoczatkowe, string numerKonta, string nazwaFirmy, string nip)
        : base(wlasciciel, saldoPoczatkowe, numerKonta)
    {
        this.nazwaFirmy = nazwaFirmy;
        this.nip = nip;
    }

    public override void PokazTyp()
    {
        Console.WriteLine($"konto firmowe");
    }
    public void PokazDaneFirmy()
    {
        Console.WriteLine($"Nazwa firmy: {nazwaFirmy} | NIP: {nip} | Saldo: {saldo}");
    }
    public void PobierzOplate(decimal kwota)
    {
        if (kwota <= 0 || kwota > saldo)
        {
            Console.WriteLine($"Nie można pobrać opłaty");
            return;
        }
        Wyplac(kwota);
        PobierzHistorie().DodajOperacje($"Pobrana opłata: {kwota} zł");
    }
}

internal class HistoriaOperacji
{
    private List<string> operacje = new List<string>();
    
    public void DodajOperacje(string opis)
    {
        operacje.Add($"{DateTime.Now:dd.MM.yy HH:mm:ss} - {opis}");
    }
    internal void PokazHistorie(KontoBankowe konto)
    {
        Console.WriteLine($"Historia dla konta: {konto.PobierzNumerKonta()} ");
        konto.PokazInformacje();
        if ( operacje.Count == 0 )
        {
            Console.WriteLine("Brak operacji");
            return;
        }

        foreach (string operacja in operacje) 
        {
            Console.WriteLine(operacja);      
        }
    }
}

class Program
{
    static void Main()
    {

        KontoBankowe konto1 = new KontoBankowe("Jan", 1000, "123456789");
        KontoBankowe konto2 = new KontoBankowe("Piotr", 2000, "987654321");
        KontoOszczednosciowe konto3 = new KontoOszczednosciowe("Bohdan", 600, "849123432", 3);
        KontoOszczednosciowe konto4 = new KontoOszczednosciowe("Michał", 100, "125328745", 4);
        KontoFirmowe konto5 = new KontoFirmowe("Jacek", 15000, "632983457", "Firma Sp. z o.o.", "1234567890");

        KontoBankowe[] konta = { konto1, konto2, konto3, konto4, konto5 };

        foreach(KontoBankowe konto in konta)
        {
            konto.PokazInformacje();
            konto.PokazTyp();
            Console.WriteLine("\n");
        }
        konto1.Wplac(500);
        konto2.Wplac(1000);
        konto3.Wplac(100);
        Console.WriteLine("\n");

        konto5.Wyplac(1000);
        konto4.Wyplac(1000);
        Console.WriteLine("\n");

        konto2.Przelew(konto1, 100);
        konto4.Przelew(konto3, 8000);
        Console.WriteLine("\n");

        konto3.NaliczOdsetki();
        Console.WriteLine("\n");

        konto5.PobierzOplate(100);
        Console.WriteLine("\n");

        konto5.PobierzHistorie().PokazHistorie(konto5);
        Console.WriteLine("\n");
        konto1.PobierzHistorie().PokazHistorie(konto1);
    }
}





















































//kontoBankowe konto1 new KontoBankowe("Jan", 2000);
//kontoBankowe konto2 new KontoBankowe("Jan", 2000);
//kontoBankowe konto3 new KontoBankowe("Jan", 2000);
//kontoBankowe konto4 new KontoBankowe("Jan", 2000);
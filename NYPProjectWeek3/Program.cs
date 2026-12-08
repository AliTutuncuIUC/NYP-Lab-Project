using System;
using System.Collections.Generic;

abstract class Cihaz
{
    private string _kimlik;

    public string Kimlik
    {
        get => _kimlik;

        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Kimlik boş olamaz.");
            }
            _kimlik = value;
        }
    }
    public string Ad {get; private set;}
    public bool AcikMi {get; private set;}

    protected Cihaz(string kimlik, string ad)
    {
        Kimlik = kimlik;
        Ad = ad;
        AcikMi = false;
    }

    public void Ac()
    {
        AcikMi = true;
    }

    public void Kapa()
    {
        AcikMi = false;
    }

    public virtual void BilgileriGoster()
    {
        Console.WriteLine($"Cihaz Adı: {Ad}\nCihaz Kimliği: {Kimlik}\nCihaz Durumu: {AcikMi}");
    }    
}

interface IAyarlanabilir<T> 
{
    void Ayarla(T deger);
}

class Klima : Cihaz, IAyarlanabilir<double>
{
    private double _hedefSicaklik = 24.0;
    public double HedefSicaklik
    {
        get => _hedefSicaklik;
        set
        {
            if (value < 16.0 || value > 30.0)
            {
                throw new ArgumentException("Klima sıcaklık ayarı kabul edilen aralıkta değil!");
            }
            _hedefSicaklik = value;
        }
    }

    public Klima(string kimlik, string ad, double hedefSicaklik) : base (kimlik, ad)
    {
        HedefSicaklik = hedefSicaklik;
    }

    public void Ayarla(double yeniAyar)
    {
        HedefSicaklik = yeniAyar;
    }

    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
        Console.WriteLine($"Hedef Sıcaklık: {HedefSicaklik}");
    }
}

class Lamba : Cihaz, IAyarlanabilir<int>
{
    private int _parlaklik = 50;
    public int Parlaklik
    {
        get => _parlaklik;
        set
        {
            if (value > 100 || value < 0)
            {
                throw new ArgumentException("Lamba parlaklığı kabul edilen aralıkta değil!");
            }
            _parlaklik = value;
        }
    }

    public Lamba(string kimlik, string ad, int parlaklik) : base (kimlik, ad)
    {
        Parlaklik = parlaklik;
    }

    public void Ayarla(int yeniParlaklik)
    {
        Parlaklik = yeniParlaklik;
    }

    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
        Console.WriteLine($"Parlaklık: {Parlaklik}");
    }
}

class GuvenlikSistemi : Cihaz
{
    public GuvenlikSistemi(string kimlik, string ad) : base (kimlik, ad) {}
}

interface IBildirimServisi
{
    void BildirimGonder(string mesaj);
}

class KonsolBildirimServisi : IBildirimServisi
{
    public void BildirimGonder(string mesaj)
    {
        Console.WriteLine($"[Bildirim] {mesaj}");
    }
}

class CihazYoneticisi
{
    private List<Cihaz> _cihazListesi;
    private IBildirimServisi _bildirimServisi;

    public CihazYoneticisi(IBildirimServisi bildirimServisi)
    {
        _bildirimServisi = bildirimServisi;
        _cihazListesi = new List<Cihaz>();
    }

    public void Yazdir()
    {
        Console.WriteLine("=== ANA MENÜ ===\n1. Cihaz Ekle\n2. Cihaz Çıkar\n3. Cihaz Aç\n4. Cihaz Kapa\n0. Çıkış\nSeçiminiz: ");
    }
    
    public bool SecimIsle()
    {
        string secim = Console.ReadLine();

        switch (secim)
        {
            case "1":
                CihazListele();
                return true;
            case "2":
                string kimlik = Console.ReadLine();
                CihazBul(kimlik);
                return true;
            case "3":
               CihazEkle();
                return true;    
            case "4":
                CihazCikar();
                return true;
            case "5":
                CihazAc();
                return true;
            case "6":
                CihazKapa();
                return true;
            case "7":
                CihazAyarla();
                return true;
            case "0":
                return false;
            default:
                Console.WriteLine("Yanlış bir değer girildi...");
                return true;

        }

    }
    
    private Cihaz CihazBul(string kimlik)
    {
        return _cihazListesi.FirstOrDefault(c => c.Kimlik == kimlik);
    }

    private void CihazListele()
    {
        foreach (var cihaz in _cihazListesi)
        {
            cihaz.BilgileriGoster();
        }
    }

    private void CihazEkle(Cihaz cihaz)
    {
        if (cihaz == null)
        {
            _bildirimServisi.BildirimGonder("Geçersiz cihaz!");
            return;
        }

        _cihazListesi.Add(cihaz);
        _bildirimServisi.BildirimGonder($"{cihaz.Ad} eklendi.");
    }

    private void CihazCikar(){}

    private void CihazAc(string kimlik)
    {
        Cihaz cihaz = CihazBul(kimlik);

        if (cihaz == null)
        {
            _bildirimServisi.BildirimGonder("Cihaz bulunamadı!");
            return;
        }

        cihaz.Ac();
        _bildirimServisi.BildirimGonder($"{cihaz.Ad} açıldı.");
    }
    
    private void CihazKapa(string kimlik)
    {

        Cihaz cihaz = CihazBul(kimlik);

        if (cihaz == null)
        {
            _bildirimServisi.BildirimGonder("Cihaz bulunamadı!");
            return;
        }

        cihaz.Kapa();
        _bildirimServisi.BildirimGonder($"{cihaz.Ad} kapatıldı.");
    }

    private void CihazAyarla(){}
}

class Program
{
    static void Main()
    {
        var cihazListesi = new List<Cihaz>();
        Klima klima1 = new Klima("1", "Klima1", 21.0);
        klima1.BilgileriGoster();
        
    }
}

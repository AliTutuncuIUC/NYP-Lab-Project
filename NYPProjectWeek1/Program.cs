using System;
using System.Collections.Generic;

public enum CihazTuru
{
    Lamba,
    Klima,
    GuvenlikSistemi
}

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
    public CihazTuru CihazTuru {get; private set;}
    public bool AcikMi {get; private set;}

    protected Cihaz(string kimlik, string ad, CihazTuru cihazTuru)
    {
        Kimlik = kimlik;
        Ad = ad;
        CihazTuru = cihazTuru;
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

    public void BilgileriGoster()
    {
        Console.WriteLine($"Cihaz Adı: {Ad}\nCihaz Kimliği: {Kimlik}\nCihaz Türü: {CihazTuru}\nCihaz Durumu: {AcikMi}");
    }    
}

interface ICihazListesiIslemleri
{
    void CihazEkle();
    void CihazCikar();
    void CihazAc();
    void CihazKapa();
}

class Menu
{
    private List<Cihaz> _cihazListesi;
    private ICihazListesiIslemleri _islemler;

    public Menu(List<Cihaz> cihazListesi)
    {
        _cihazListesi = cihazListesi;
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
               _islemler.CihazEkle();
                return true;
            case "2":
                _islemler.CihazCikar();
                return true;
            case "3":
                _islemler.CihazAc();
                return true;
            case "4":
                _islemler.CihazKapa();
                return true;
            case "0":
                return false;
            default:
                Console.WriteLine("Yanlış bir değer girildi...");
                return true;

        }

    }

}

class Program
{
    static void Main()
    {
        var cihazListesi = new List<Cihaz>();
        
    }
}

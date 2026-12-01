using System;
using System.Collections.Generic;

interface IAyarlanabilir
{
    string AyarAdi { get; }
    bool Ayarla(int deger);
}

abstract class Cihaz
{
    public int Kimlik { get; private set; }
    public string Ad { get; private set; }
    public bool AcikMi { get; private set; }

    public abstract string TurAdi { get; }

    protected Cihaz(int kimlik, string ad)
    {
        Kimlik = kimlik;
        Ad = ad;
        AcikMi = false;
    }

    public void Ac()
    {
        if (AcikMi)
        {
            Console.WriteLine($"{Ad} zaten acik.");
            return;
        }
        AcikMi = true;
        Console.WriteLine($"{Ad} acildi.");
    }

    public void Kapat()
    {
        if (!AcikMi)
        {
            Console.WriteLine($"{Ad} zaten kapali.");
            return;
        }
        AcikMi = false;
        Console.WriteLine($"{Ad} kapatildi.");
    }

    protected abstract string EkBilgi();

    public void BilgileriGoster()
    {
        string durum = AcikMi ? "Acik" : "Kapali";
        Console.WriteLine($"Kimlik: {Kimlik,-4} Ad: {Ad,-20} Tur: {TurAdi,-17} Durum: {durum,-7} {EkBilgi()}");
    }
}

class Lamba : Cihaz, IAyarlanabilir
{
    public const int MinParlaklik = 1;
    public const int MaxParlaklik = 100;

    public int Parlaklik { get; private set; }

    public override string TurAdi => "Lamba";
    public string AyarAdi => $"Parlaklik (%{MinParlaklik}-%{MaxParlaklik})";

    public Lamba(int kimlik, string ad) : base(kimlik, ad)
    {
        Parlaklik = 50;
    }

    public bool Ayarla(int deger)
    {
        if (!AcikMi)
        {
            Console.WriteLine($"Hata: {Ad} kapali. Kapali bir lamba ayarlanamaz.");
            return false;
        }
        if (deger < MinParlaklik || deger > MaxParlaklik)
        {
            Console.WriteLine($"Hata: Parlaklik {MinParlaklik}-{MaxParlaklik} arasinda olmalidir. Mevcut deger (%{Parlaklik}) korundu.");
            return false;
        }
        Parlaklik = deger;
        Console.WriteLine($"{Ad} parlakligi %{Parlaklik} olarak ayarlandi.");
        return true;
    }

    protected override string EkBilgi() => $"Parlaklik: %{Parlaklik}";
}

class Klima : Cihaz, IAyarlanabilir
{
    public const int MinSicaklik = 16;
    public const int MaxSicaklik = 30;

    public int HedefSicaklik { get; private set; }

    public override string TurAdi => "Klima";
    public string AyarAdi => $"Hedef sicaklik ({MinSicaklik}-{MaxSicaklik} °C)";

    public Klima(int kimlik, string ad) : base(kimlik, ad)
    {
        HedefSicaklik = 24;
    }

    public bool Ayarla(int deger)
    {
        if (!AcikMi)
        {
            Console.WriteLine($"Hata: {Ad} kapali. Kapali bir klima ayarlanamaz.");
            return false;
        }
        if (deger < MinSicaklik || deger > MaxSicaklik)
        {
            Console.WriteLine($"Hata: Sicaklik {MinSicaklik}-{MaxSicaklik} °C arasinda olmalidir. Mevcut deger ({HedefSicaklik} °C) korundu.");
            return false;
        }
        HedefSicaklik = deger;
        Console.WriteLine($"{Ad} hedef sicakligi {HedefSicaklik} °C olarak ayarlandi.");
        return true;
    }

    protected override string EkBilgi() => $"Hedef sicaklik: {HedefSicaklik} °C";
}

class GuvenlikSistemi : Cihaz
{
    public override string TurAdi => "Guvenlik Sistemi";

    public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad)
    {
    }

    protected override string EkBilgi() => AcikMi ? "(Devrede)" : "(Devre disi)";
}

class Program
{
    static void Main()
    {
        List<Cihaz> cihazlar = new List<Cihaz>
        {
            new Lamba(1, "Salon Lambasi"),
            new Lamba(2, "Yatak Odasi Lambasi"),
            new Klima(3, "Salon Klimasi"),
            new GuvenlikSistemi(4, "Guvenlik Sistemi")
        };

        bool devam = true;
        while (devam)
        {
            Console.WriteLine();
            Console.WriteLine("===== AKILLI EV MENUSU =====");
            Console.WriteLine("1 - Cihazlari listele");
            Console.WriteLine("2 - Yeni cihaz ekle");
            Console.WriteLine("3 - Cihaz ac");
            Console.WriteLine("4 - Cihaz kapat");
            Console.WriteLine("5 - Cihaz ayarla");
            Console.WriteLine("0 - Cikis");
            Console.Write("Seciminiz: ");

            string? secim = Console.ReadLine();
            Console.WriteLine();

            switch (secim)
            {
                case "1":
                    CihazlariListele(cihazlar);
                    break;
                case "2":
                    CihazEkle(cihazlar);
                    break;
                case "3":
                    CihazSec(cihazlar)?.Ac();
                    break;
                case "4":
                    CihazSec(cihazlar)?.Kapat();
                    break;
                case "5":
                    CihazAyarla(cihazlar);
                    break;
                case "0":
                case null:
                    devam = false;
                    Console.WriteLine("Programdan cikiliyor...");
                    break;
                default:
                    Console.WriteLine("Hata: Gecersiz secim! Lutfen menudeki numaralardan birini girin.");
                    break;
            }
        }
    }

    static void CihazlariListele(List<Cihaz> cihazlar)
    {
        if (cihazlar.Count == 0)
        {
            Console.WriteLine("Sistemde kayitli cihaz yok.");
            return;
        }

        Console.WriteLine("--- Cihaz Listesi ---");
        foreach (Cihaz c in cihazlar)
        {
            c.BilgileriGoster();
        }
    }

    static void CihazEkle(List<Cihaz> cihazlar)
    {
        Console.Write("Cihaz kimligi (sayi): ");
        if (!int.TryParse(Console.ReadLine(), out int kimlik))
        {
            Console.WriteLine("Hata: Kimlik bir sayi olmalidir.");
            return;
        }

        if (KimlikIleBul(cihazlar, kimlik) != null)
        {
            Console.WriteLine($"Hata: {kimlik} kimligine sahip bir cihaz zaten var.");
            return;
        }

        Console.Write("Cihaz adi: ");
        string? ad = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(ad))
        {
            Console.WriteLine("Hata: Cihaz adi bos olamaz.");
            return;
        }
        ad = ad.Trim();

        Console.WriteLine("Cihaz turu:");
        Console.WriteLine("  1 - Lamba");
        Console.WriteLine("  2 - Klima");
        Console.WriteLine("  3 - Guvenlik Sistemi");
        Console.Write("Tur seciniz: ");

        Cihaz yeni;
        switch (Console.ReadLine())
        {
            case "1":
                yeni = new Lamba(kimlik, ad);
                break;
            case "2":
                yeni = new Klima(kimlik, ad);
                break;
            case "3":
                yeni = new GuvenlikSistemi(kimlik, ad);
                break;
            default:
                Console.WriteLine("Hata: Gecersiz tur secimi.");
                return;
        }

        cihazlar.Add(yeni);
        Console.WriteLine($"{yeni.Ad} sisteme eklendi (baslangic durumu: kapali).");
    }

    static void CihazAyarla(List<Cihaz> cihazlar)
    {
        Cihaz? cihaz = CihazSec(cihazlar);
        if (cihaz == null)
            return;

        if (cihaz is not IAyarlanabilir ayarlanabilir)
        {
            Console.WriteLine($"{cihaz.Ad} ayarlanabilir bir cihaz degildir. Yalnizca acilip kapatilabilir.");
            return;
        }

        if (!cihaz.AcikMi)
        {
            Console.WriteLine($"Hata: {cihaz.Ad} kapali. Kapali bir cihaz ayarlanamaz, once cihazi acin.");
            return;
        }

        Console.Write($"Yeni {ayarlanabilir.AyarAdi}: ");
        if (!int.TryParse(Console.ReadLine(), out int deger))
        {
            Console.WriteLine("Hata: Gecerli bir sayi girilmedi. Mevcut deger korundu.");
            return;
        }

        ayarlanabilir.Ayarla(deger);
    }

    static Cihaz? CihazSec(List<Cihaz> cihazlar)
    {
        Console.Write("Cihaz kimligi: ");
        if (!int.TryParse(Console.ReadLine(), out int kimlik))
        {
            Console.WriteLine("Hata: Kimlik bir sayi olmalidir.");
            return null;
        }

        Cihaz? cihaz = KimlikIleBul(cihazlar, kimlik);
        if (cihaz == null)
        {
            Console.WriteLine($"Hata: {kimlik} kimligine sahip bir cihaz bulunamadi.");
        }
        return cihaz;
    }

    static Cihaz? KimlikIleBul(List<Cihaz> cihazlar, int kimlik)
    {
        foreach (Cihaz c in cihazlar)
        {
            if (c.Kimlik == kimlik)
                return c;
        }
        return null;
    }
}

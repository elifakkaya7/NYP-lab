using System;
using System.Collections.Generic;

interface IBildirimServisi
{
    void BildirimGonder(string mesaj);
}

class KonsolBildirimServisi : IBildirimServisi
{
    public void BildirimGonder(string mesaj)
    {
        Console.WriteLine($"[BILDIRIM] {mesaj}");
    }
}

interface IAyarlanabilir
{
    string AyarAdi { get; }
    string AyarBilgisi { get; }
    bool DegerGecerliMi(int deger);
    void Ayarla(int deger);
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
        AcikMi = true;
    }

    public void Kapat()
    {
        AcikMi = false;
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
    public string AyarBilgisi => $"parlakligi %{Parlaklik} olarak";

    public Lamba(int kimlik, string ad) : base(kimlik, ad)
    {
        Parlaklik = 50;
    }

    public bool DegerGecerliMi(int deger)
    {
        return deger >= MinParlaklik && deger <= MaxParlaklik;
    }

    public void Ayarla(int deger)
    {
        if (!AcikMi || !DegerGecerliMi(deger))
            return;

        Parlaklik = deger;
    }

    protected override string EkBilgi() => $"Parlaklik: %{Parlaklik}";
}

class Klima : Cihaz, IAyarlanabilir
{
    public const int MinSicaklik = 16;
    public const int MaxSicaklik = 30;

    public int HedefSicaklik { get; private set; }

    public override string TurAdi => "Klima";
    public string AyarAdi => $"Hedef sicaklik ({MinSicaklik}-{MaxSicaklik} derece)";
    public string AyarBilgisi => $"{HedefSicaklik} dereceye";

    public Klima(int kimlik, string ad) : base(kimlik, ad)
    {
        HedefSicaklik = 24;
    }

    public bool DegerGecerliMi(int deger)
    {
        return deger >= MinSicaklik && deger <= MaxSicaklik;
    }

    public void Ayarla(int deger)
    {
        if (!AcikMi || !DegerGecerliMi(deger))
            return;

        HedefSicaklik = deger;
    }

    protected override string EkBilgi() => $"Hedef sicaklik: {HedefSicaklik} derece";
}

class GuvenlikSistemi : Cihaz
{
    public override string TurAdi => "Guvenlik Sistemi";

    public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad)
    {
    }

    protected override string EkBilgi() => AcikMi ? "(Devrede)" : "(Devre disi)";
}

class CihazYoneticisi
{
    private readonly List<Cihaz> cihazlar = new List<Cihaz>();
    private readonly IBildirimServisi bildirimServisi;

    public CihazYoneticisi(IBildirimServisi bildirimServisi)
    {
        this.bildirimServisi = bildirimServisi;
    }

    public void CihazEkle(Cihaz cihaz)
    {
        if (CihazBul(cihaz.Kimlik) != null)
        {
            Console.WriteLine($"Hata: {cihaz.Kimlik} kimligine sahip bir cihaz zaten var.");
            return;
        }

        cihazlar.Add(cihaz);
        bildirimServisi.BildirimGonder($"{cihaz.Ad} sisteme eklendi.");
    }

    public Cihaz? CihazBul(int kimlik)
    {
        foreach (Cihaz c in cihazlar)
        {
            if (c.Kimlik == kimlik)
                return c;
        }
        return null;
    }

    public void CihazlariListele()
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

    public void CihazAc(int kimlik)
    {
        Cihaz? cihaz = MevcutCihaziGetir(kimlik);
        if (cihaz == null)
            return;

        if (cihaz.AcikMi)
        {
            Console.WriteLine($"Bilgi: {cihaz.Ad} zaten acik.");
            return;
        }

        cihaz.Ac();
        bildirimServisi.BildirimGonder($"{cihaz.Ad} acildi.");
    }

    public void CihazKapat(int kimlik)
    {
        Cihaz? cihaz = MevcutCihaziGetir(kimlik);
        if (cihaz == null)
            return;

        if (!cihaz.AcikMi)
        {
            Console.WriteLine($"Bilgi: {cihaz.Ad} zaten kapali.");
            return;
        }

        cihaz.Kapat();
        bildirimServisi.BildirimGonder($"{cihaz.Ad} kapatildi.");
    }

    public IAyarlanabilir? AyarlanabilirCihazGetir(int kimlik)
    {
        Cihaz? cihaz = MevcutCihaziGetir(kimlik);
        if (cihaz == null)
            return null;

        if (cihaz is not IAyarlanabilir ayarlanabilir)
        {
            Console.WriteLine($"Hata: {cihaz.Ad} ayarlanabilir bir cihaz degildir. Yalnizca acilip kapatilabilir.");
            return null;
        }

        if (!cihaz.AcikMi)
        {
            Console.WriteLine($"Hata: {cihaz.Ad} kapali. Kapali bir cihaz ayarlanamaz, once cihazi acin.");
            return null;
        }

        return ayarlanabilir;
    }

    public void CihazAyarla(int kimlik, int deger)
    {
        IAyarlanabilir? ayarlanabilir = AyarlanabilirCihazGetir(kimlik);
        if (ayarlanabilir == null)
            return;

        if (!ayarlanabilir.DegerGecerliMi(deger))
        {
            Console.WriteLine($"Hata: Gecersiz deger. {ayarlanabilir.AyarAdi} araliginda bir deger girin. Mevcut deger korundu.");
            return;
        }

        ayarlanabilir.Ayarla(deger);

        Cihaz cihaz = (Cihaz)ayarlanabilir;
        bildirimServisi.BildirimGonder($"{cihaz.Ad} {ayarlanabilir.AyarBilgisi} ayarlandi.");
    }

    private Cihaz? MevcutCihaziGetir(int kimlik)
    {
        Cihaz? cihaz = CihazBul(kimlik);
        if (cihaz == null)
        {
            Console.WriteLine($"Hata: {kimlik} kimligine sahip bir cihaz bulunamadi.");
        }
        return cihaz;
    }
}

class Program
{
    static void Main()
    {
        IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
        CihazYoneticisi yonetici = new CihazYoneticisi(bildirimServisi);

        yonetici.CihazEkle(new Lamba(1, "Salon Lambasi"));
        yonetici.CihazEkle(new Lamba(2, "Yatak Odasi Lambasi"));
        yonetici.CihazEkle(new Klima(3, "Salon Klimasi"));
        yonetici.CihazEkle(new GuvenlikSistemi(4, "Guvenlik Sistemi"));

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
                    yonetici.CihazlariListele();
                    break;
                case "2":
                    CihazEkleMenusu(yonetici);
                    break;
                case "3":
                    if (KimlikOku(out int acilacak))
                        yonetici.CihazAc(acilacak);
                    break;
                case "4":
                    if (KimlikOku(out int kapatilacak))
                        yonetici.CihazKapat(kapatilacak);
                    break;
                case "5":
                    CihazAyarlaMenusu(yonetici);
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

    static bool KimlikOku(out int kimlik)
    {
        Console.Write("Cihaz kimligi: ");
        if (!int.TryParse(Console.ReadLine(), out kimlik))
        {
            Console.WriteLine("Hata: Kimlik bir sayi olmalidir.");
            return false;
        }
        return true;
    }

    static void CihazEkleMenusu(CihazYoneticisi yonetici)
    {
        if (!KimlikOku(out int kimlik))
            return;

        if (yonetici.CihazBul(kimlik) != null)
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

        yonetici.CihazEkle(yeni);
    }

    static void CihazAyarlaMenusu(CihazYoneticisi yonetici)
    {
        if (!KimlikOku(out int kimlik))
            return;

        IAyarlanabilir? ayarlanabilir = yonetici.AyarlanabilirCihazGetir(kimlik);
        if (ayarlanabilir == null)
            return;

        Console.Write($"Yeni {ayarlanabilir.AyarAdi}: ");
        if (!int.TryParse(Console.ReadLine(), out int deger))
        {
            Console.WriteLine("Hata: Gecerli bir sayi girilmedi. Mevcut deger korundu.");
            return;
        }

        yonetici.CihazAyarla(kimlik, deger);
    }
}

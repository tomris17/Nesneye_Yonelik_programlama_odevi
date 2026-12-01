using System;
using System.Collections.Generic;
using System.Linq;

public enum CihazTuru
{
    Lamba = 1,
    Klima = 2,
    GuvenlikSistemi = 3
}

public interface IAyarlanabilir
{
    bool AyarDegeriniGuncelle(int yeniDeger);
}

public abstract class Cihaz
{
    private string kimlik;
    private string ad;
    private CihazTuru tur;
    private bool acikMi;

    public string Kimlik { get { return kimlik; } }
    public string Ad { get { return ad; } }
    public CihazTuru Tur { get { return tur; } }
    public bool AcikMi { get { return acikMi; } }

    protected Cihaz(string kimlik, string ad, CihazTuru tur)
    {
        this.kimlik = kimlik;
        this.ad = ad;
        this.tur = tur;
        this.acikMi = false;
    }

    public void Ac()
    {
        if (acikMi)
            Console.WriteLine("[{0}] zaten açık.", ad);
        else
        {
            acikMi = true;
            Console.WriteLine("[{0}] açıldı.", ad);
        }
    }

    public void Kapat()
    {
        if (!acikMi)
            Console.WriteLine("[{0}] zaten kapalı.", ad);
        else
        {
            acikMi = false;
            Console.WriteLine("[{0}] kapatıldı.", ad);
        }
    }

    public abstract void BilgileriGoster();
}

public class Lamba : Cihaz, IAyarlanabilir
{
    private int parlaklik;

    public int Parlaklik { get { return parlaklik; } }

    public Lamba(string kimlik, string ad)
        : base(kimlik, ad, CihazTuru.Lamba)
    {
        this.parlaklik = 50;
    }

    public bool AyarDegeriniGuncelle(int yeniParlaklik)
    {
        if (yeniParlaklik < 1 || yeniParlaklik > 100)
            return false;

        parlaklik = yeniParlaklik;
        return true;
    }

    public override void BilgileriGoster()
    {
        string durum = AcikMi ? "AÇIK" : "KAPALI";
        Console.WriteLine("{0,-6} {1,-22} {2,-16} {3,-8} Parlaklık: %{4}",
            Kimlik, Ad, Tur, durum, parlaklik);
    }
}

public class Klima : Cihaz, IAyarlanabilir
{
    private int hedefSicaklik;

    public int HedefSicaklik { get { return hedefSicaklik; } }

    public Klima(string kimlik, string ad)
        : base(kimlik, ad, CihazTuru.Klima)
    {
        this.hedefSicaklik = 24;
    }

    public bool AyarDegeriniGuncelle(int yeniSicaklik)
    {
        if (yeniSicaklik < 16 || yeniSicaklik > 30)
            return false;

        hedefSicaklik = yeniSicaklik;
        return true;
    }

    public override void BilgileriGoster()
    {
        string durum = AcikMi ? "AÇIK" : "KAPALI";
        Console.WriteLine("{0,-6} {1,-22} {2,-16} {3,-8} Hedef Sıcaklık: {4} °C",
            Kimlik, Ad, Tur, durum, hedefSicaklik);
    }
}

public class GuvenlikSistemi : Cihaz
{
    public GuvenlikSistemi(string kimlik, string ad)
        : base(kimlik, ad, CihazTuru.GuvenlikSistemi)
    {
    }

    public override void BilgileriGoster()
    {
        string durum = AcikMi ? "AÇIK" : "KAPALI";
        Console.WriteLine("{0,-6} {1,-22} {2,-16} Durum: {3}",
            Kimlik, Ad, Tur, durum);
    }
}

public class Program
{
    static void MenuYazdir()
    {
        Console.WriteLine("\n--- Evdeki Cihazları Yönet ---");
        Console.WriteLine("[1] Cihazları listele");
        Console.WriteLine("[2] Yeni cihaz ekle");
        Console.WriteLine("[3] Cihaz aç");
        Console.WriteLine("[4] Cihaz kapat");
        Console.WriteLine("[5] Cihaz Ayarla");
        Console.WriteLine("[6] Çıkış");
        Console.Write("> ");
    }

    static Cihaz CihazAra(List<Cihaz> liste, string kimlik)
    {
        Cihaz sonuc = liste.FirstOrDefault(c => c.Kimlik == kimlik);
        if (sonuc == null)
            Console.WriteLine("Hata: '{0}' kimlikli bir cihaz yok!", kimlik);
        return sonuc;
    }

    static Cihaz CihazOlustur(string kimlik, string ad, CihazTuru tur)
    {
        switch (tur)
        {
            case CihazTuru.Lamba:
                return new Lamba(kimlik, ad);
            case CihazTuru.Klima:
                return new Klima(kimlik, ad);
            case CihazTuru.GuvenlikSistemi:
                return new GuvenlikSistemi(kimlik, ad);
            default:
                return null;
        }
    }

    static void Listele(List<Cihaz> liste)
    {
        if (liste.Count == 0)
        {
            Console.WriteLine("Hiç cihaz yok.");
            return;
        }

        Console.WriteLine("{0,-6} {1,-22} {2,-16} {3,-8} {4}",
            "KİMLİK", "AD", "TÜR", "DURUM", "AYAR / DETAY");
        for (int i = 0; i < liste.Count; i++)
            liste[i].BilgileriGoster();
    }

    static void CihazEkle(List<Cihaz> liste)
    {
        Console.Write("Kimlik: ");
        string kimlik = Console.ReadLine().Trim();

        if (liste.Any(c => c.Kimlik == kimlik))
        {
            Console.WriteLine("Hata: Bu kimlik zaten kullanılıyor!");
            return;
        }

        Console.Write("Ad: ");
        string ad = Console.ReadLine();

        Console.WriteLine("Tür seçin:");
        foreach (CihazTuru t in Enum.GetValues(typeof(CihazTuru)))
            Console.WriteLine("  {0} = {1}", (int)t, t);
        Console.Write("> ");

        int secim;
        if (!int.TryParse(Console.ReadLine(), out secim) || !Enum.IsDefined(typeof(CihazTuru), secim))
        {
            Console.WriteLine("Hata: Geçersiz tür!");
            return;
        }

        Cihaz yeniCihaz = CihazOlustur(kimlik, ad, (CihazTuru)secim);
        liste.Add(yeniCihaz);
        Console.WriteLine("Cihaz eklendi.");
    }

    static void CihazAyarla(List<Cihaz> liste)
    {
        Console.Write("Kimlik: ");
        string kimlik = Console.ReadLine().Trim();

        Cihaz cihaz = CihazAra(liste, kimlik);
        if (cihaz == null)
            return;

        if (!cihaz.AcikMi)
        {
            Console.WriteLine("Hata: '{0}' kapalı olduğu için ayarlanamaz!", cihaz.Ad);
            return;
        }

        IAyarlanabilir ayarlanabilirCihaz = cihaz as IAyarlanabilir;
        if (ayarlanabilirCihaz == null)
        {
            Console.WriteLine("'{0}' ({1}) ayarlanabilir bir cihaz değildir.", cihaz.Ad, cihaz.Tur);
            return;
        }

        if (cihaz is Lamba lamba)
        {
            Console.Write("Yeni parlaklık değeri girin (1-100, mevcut: %{0}): ", lamba.Parlaklik);
            int deger;
            if (!int.TryParse(Console.ReadLine(), out deger) || !lamba.AyarDegeriniGuncelle(deger))
            {
                Console.WriteLine("Geçersiz parlaklık değeri! Mevcut değer (%{0}) korundu.", lamba.Parlaklik);
                return;
            }
            Console.WriteLine("[{0}] parlaklığı %{1} olarak ayarlandı.", lamba.Ad, lamba.Parlaklik);
        }
        else if (cihaz is Klima klima)
        {
            Console.Write("Yeni hedef sıcaklık girin (16-30 °C, mevcut: {0} °C): ", klima.HedefSicaklik);
            int sicaklik;
            if (!int.TryParse(Console.ReadLine(), out sicaklik) || !klima.AyarDegeriniGuncelle(sicaklik))
            {
                Console.WriteLine("Geçersiz sıcaklık değeri! Mevcut değer ({0} °C) korundu.", klima.HedefSicaklik);
                return;
            }
            Console.WriteLine("[{0}] hedef sıcaklığı {1} °C olarak ayarlandı.", klima.Ad, klima.HedefSicaklik);
        }
    }

    public static void Main()
    {
        List<Cihaz> cihazlar = new List<Cihaz>
        {
            new Lamba("L01", "Mutfak Lambası"),
            new Klima("K01", "Salon Kliması"),
            new GuvenlikSistemi("G01", "Kapı Alarmı")
        };

        while (true)
        {
            MenuYazdir();
            string giris = Console.ReadLine();

            if (giris == "1")
            {
                Listele(cihazlar);
            }
            else if (giris == "2")
            {
                CihazEkle(cihazlar);
            }
            else if (giris == "3" || giris == "4")
            {
                Console.Write("Kimlik: ");
                Cihaz c = CihazAra(cihazlar, Console.ReadLine().Trim());
                if (c != null)
                {
                    if (giris == "3") c.Ac();
                    else c.Kapat();
                }
            }
            else if (giris == "5")
            {
                CihazAyarla(cihazlar);
            }
            else if (giris == "6")
            {
                Console.WriteLine("Görüşürüz!");
                break;
            }
            else
            {
                Console.WriteLine("Geçersiz seçenek.");
            }
        }
    }
}

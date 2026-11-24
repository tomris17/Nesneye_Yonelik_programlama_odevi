using System;
using System.Collections.Generic;
using System.Linq;

public enum CihazTuru
{
    Lamba = 1,
    Klima = 2,
    GuvenlikSistemi = 3
}

public class Cihaz
{
    private string kimlik;
    private string ad;
    private CihazTuru tur;
    private bool acikMi;

    public string Kimlik { get { return kimlik; } }
    public string Ad { get { return ad; } }
    public CihazTuru Tur { get { return tur; } }
    public bool AcikMi { get { return acikMi; } }

    // Yeni oluşturulan cihaz her zaman kapalı başlar
    public Cihaz(string kimlik, string ad, CihazTuru tur)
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

    public void BilgileriGoster()
    {
        Console.WriteLine("{0,-6} {1,-22} {2,-16} {3}",
            kimlik, ad, tur, acikMi ? "AÇIK" : "KAPALI");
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
        Console.WriteLine("[5] Çıkış");
        Console.Write("> ");
    }

    // Olmayan cihazda null döner ve hata mesajı yazar (10. madde)
    static Cihaz CihazAra(List<Cihaz> liste, string kimlik)
    {
        Cihaz sonuc = liste.FirstOrDefault(c => c.Kimlik == kimlik);
        if (sonuc == null)
            Console.WriteLine("Hata: '{0}' kimlikli bir cihaz yok!", kimlik);
        return sonuc;
    }

    static void Listele(List<Cihaz> liste)
    {
        if (liste.Count == 0)
        {
            Console.WriteLine("Hiç cihaz yok.");
            return;
        }
        Console.WriteLine("{0,-6} {1,-22} {2,-16} {3}", "KİMLİK", "AD", "TÜR", "DURUM");
        for (int i = 0; i < liste.Count; i++)
            liste[i].BilgileriGoster();
    }

    static void CihazEkle(List<Cihaz> liste)
    {
        Console.Write("Kimlik: ");
        string kimlik = Console.ReadLine().Trim();

        // 9. madde: aynı kimlik ikinci kez eklenemez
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

        liste.Add(new Cihaz(kimlik, ad, (CihazTuru)secim));
        Console.WriteLine("Cihaz eklendi.");
    }

    public static void Main()
    {
        // 7. madde: cihazlar Main içinde List<Cihaz> ile tutulur
        List<Cihaz> cihazlar = new List<Cihaz>
        {
            new Cihaz("L01", "Mutfak Lambası", CihazTuru.Lamba),
            new Cihaz("K01", "Salon Kliması", CihazTuru.Klima),
            new Cihaz("G01", "Kapı Alarmı", CihazTuru.GuvenlikSistemi)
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

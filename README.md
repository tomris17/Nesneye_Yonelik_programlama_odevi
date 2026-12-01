# Akıllı Ev Cihaz Yönetim Sistemi (Hafta 1 - Hafta 2)

Bu proje, C# ile nesne yönelimli programlama (OOP) prensipleri kullanılarak geliştirilmiş bir akıllı ev cihaz yönetim konsol uygulamasıdır. Mevcut `Nesneye_Yonelik_programlama_odevi2` repository'si üzerinde Hafta 1 yapısından devam edilerek Hafta 2 isterleri uygulanmıştır[cite: 1, 2, 3, 5].

## Hafta 1'deki `Cihaz` Sınıfı Hafta 2'de Nasıl Değişti?

* Hafta 1'de doğrudan nesne üretilebilen somut bir `Cihaz` sınıfı varken, Hafta 2'de `Cihaz` sınıfı **`abstract` (soyut) temel sınıfa** dönüştürüldü[cite: 1, 2].
* Tüm cihazlarda ortak olan `Kimlik`, `Ad`, `Tur` ve `AcikMi` bilgileri ile `Ac()` ve `Kapat()` davranışları `Cihaz` içinde korunmaya devam etti; cihazların her zaman kapalı (`acikMi = false`) başlaması sağlandı[cite: 1, 2].
* Her cihaz türünün kendi bilgisini farklı formatta gösterebilmesi için `BilgileriGoster()` metodu `abstract` olarak tanımlandı ve alt sınıflarda `override` edildi[cite: 2, 3].

## Neden `Lamba`, `Klima` ve `GuvenlikSistemi` Ayrı Sınıflara Ayrıldı?

* Her cihaz türünün kendine özgü ayar alanları, sınır kuralları ve listeleme detayları bulunuyor[cite: 1, 2, 3].
* `Lamba` sınıfına başlangıç değeri `%50` ve geçerli aralığı `1-100` olan `Parlaklik` özelliği eklendi; cihaz kapatılıp açılsa veya geçersiz değer girilse bile mevcut değer korunur[cite: 1, 2, 3].
* `Klima` sınıfına başlangıç değeri `24 °C` ve geçerli aralığı `16-30 °C` olan `HedefSicaklik` özelliği eklendi; geçersiz değer girildiğinde mevcut sıcaklık korunur[cite: 1, 2, 3].
* `GuvenlikSistemi` sınıfı yalnızca açılıp kapatılan ve durum bilgisi gösteren bağımsız bir tür olarak modellendi[cite: 1, 2, 3].

## `IAyarlanabilir` Neden Yalnızca `Lamba` ve `Klima`da Kullanıldı?

* `IAyarlanabilir` arayüzü, değer güncellemesi yapılabilen cihazları ortak bir sözleşmede toplamak için oluşturuldu[cite: 2].
* `Lamba` (parlaklık) ve `Klima` (hedef sıcaklık) ayarlanabilir değerlere sahipken, `GuvenlikSistemi` yalnızca açılıp kapatılır ve sayısal/ayarlanabilir bir parametre taşımaz[cite: 1, 2, 3].
* Bu sayede `[5] Cihaz Ayarla` menü seçeneğinde `IAyarlanabilir` kontrolü yapılarak ayarlanabilir olmayan cihazlar için uygun uyarı verile

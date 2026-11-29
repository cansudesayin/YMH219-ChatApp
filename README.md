# YMH219 - İstemci-Sunucu Chat Uygulaması

TCP/IP üzerinden çalışan, Windows Forms ile geliştirilmiş temel bir istemci-sunucu sohbet uygulaması. Bir sunucu ve bir veya birden fazla istemci, aynı bilgisayarda veya aynı yerel ağda birbirleriyle mesajlaşabilir. Tüm ağ işlemleri `async/await` ile yapılır; arayüz bağlantı ve mesaj beklerken donmaz.

Bu proje **Nesne Tabanlı Programlama (YMH 219)** dersi ek uygulama ödevi kapsamında hazırlanmıştır.

## Kullanılan Teknolojiler

- **Dil:** C#
- **Platform:** .NET 10 (Windows Forms)
- **Geliştirme ortamı:** Visual Studio Community 2026
- **Ağ iletişimi:** `System.Net.Sockets` (`TcpListener`, `TcpClient`, `NetworkStream`)
- **Okuma/yazma:** `StreamReader` / `StreamWriter` (UTF-8, satır tabanlı)
- **Mesaj biçimi:** `System.Text.Json` (her mesaj tek satır JSON)
- **Eşzamansız işlemler:** `async` / `await`
- **NuGet paketleri:** Ek bir NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma

**Gereksinimler:** Windows, Visual Studio 2026 (".NET masaüstü geliştirme" iş yükü ile) ya da .NET 10 SDK.

1. Depoyu klonlayın:
   ```bash
   git clone https://github.com/cansudesayin/YMH219-ChatApp.git
   ```
2. `YMH219-ChatApp.slnx` dosyasını Visual Studio ile açın ve **F5** ile çalıştırın.
3. Açılan ana menüden **Sunucu Penceresi Aç** → port (varsayılan 5000) → **Sunucuyu Başlat**.
4. Ana menüden **İstemci Penceresi Aç** → sunucu adresi (`127.0.0.1`), port ve kullanıcı adı → **Bağlan**. Birden fazla istemci penceresi açılabilir.

Komut satırından:

```bash
cd YMH219-ChatApp
dotnet run --project ChatApp
```

**Yerel ağda kullanım:** Sunucunun çalıştığı bilgisayarın yerel IP adresini (`ipconfig` ile görülebilir) istemcide sunucu adresi olarak girin. Windows Güvenlik Duvarı'nın uygulamaya izin vermesi gerekir.

## Temel Özellikler

**Sunucu**
- Belirtilen portta `TcpListener` ile bağlantıları dinler; **Başlat / Durdur** butonları ve renkli durum göstergesi bulunur.
- Bağlanan istemcilerin **kullanıcı adı, IP:port adresi ve bağlanma zamanı** listede gösterilir.
- Gelen mesajları tüm bağlı istemcilere dağıtır (aynı odada çoklu istemci).
- Katılma / ayrılma bilgilerini tüm istemcilere sistem mesajı olarak bildirir.
- Port kullanımdaysa uygulama kapanmadan hata mesajı gösterir.

**İstemci**
- Sunucu adresi, port ve kullanıcı adı ile **Bağlan**; **Bağlantıyı Kes** ile ayrılma.
- **Mesaj Gönder** (buton veya Enter tuşu); gönderilen ve alınan mesajlar **zaman bilgisiyle** gösterilir.
- Bağlantı durumu göstergesi (● BAĞLI / ○ BAĞLI DEĞİL).
- **Sohbet geçmişini .txt dosyasına kaydetme.**
- Sunucu kapalıysa, adres yanlışsa (5 saniye zaman aşımı) veya bağlantı koparsa uygulama kapanmaz; kullanıcıya anlaşılır mesaj gösterilir.

## Sınıf Tasarımı

| Sınıf | Görevi |
|---|---|
| `Mesaj` | Mesaj türü (`MesajTuru` enum: Katil, Sohbet, Ayril, Sistem), gönderen, içerik ve zaman; JSON'a/JSON'dan dönüştürme |
| `ChatSunucu` | `TcpListener` ile bağlantı kabulü, istemci listesi, mesajları herkese dağıtma; olaylarla (`event`) arayüzü bilgilendirme |
| `BagliIstemci` | Sunucu tarafında tek bir bağlı istemci: `TcpClient`, okuyucu/yazıcı, kullanıcı adı ve adres |
| `ChatIstemci` | `TcpClient` ile bağlanma, mesaj gönderme, gelen mesajları dinleme ve bağlantıyı kesme |
| `SunucuForm` / `IstemciForm` | Sunucu ve istemci arayüzleri |
| `Form1` | Ana menü (sunucu ve istemci pencerelerini açar) |

**İletişim protokolü:** Her mesaj tek satırlık bir JSON metni olarak gönderilir. İstemci bağlanınca önce `Katil` mesajıyla kullanıcı adını bildirir; sohbet mesajları `Sohbet`, ayrılma `Ayril` türüyle gönderilir. Sunucu, gönderen adını kendi kaydından alır (başka kullanıcı adına mesaj gönderilemez).

## Ekran Görüntüleri

**Sunucu ve iki istemci: bağlı istemciler listesi ve mesajlaşma**

![Sunucu ve iki istemci](ekran-goruntuleri/ekran1.png)

**Bağlantının kesilmesi, sunucunun durdurulması ve bağlantı hatası mesajı**

![Hata yönetimi](ekran-goruntuleri/ekran2.png)

## Bilinen Sınırlamalar ve Geliştirme Notları

- Tek bir ortak sohbet odası vardır; özel mesaj desteği yoktur.
- Mesajlar şifrelenmeden (düz metin) gönderilir; yalnızca güvenilir yerel ağda kullanılmalıdır.
- Aynı kullanıcı adıyla birden fazla istemci bağlanabilir (kullanıcı adı benzersizliği kontrol edilmez).
- Sunucu mesaj geçmişini saklamaz; sonradan katılan istemci önceki mesajları göremez.
- İleride eklenebilecekler: özel mesaj, kullanıcı adı benzersizliği, birden fazla oda, sunucu tarafında geçmiş kaydı.

## Öğrenci Bilgileri

- **Ad Soyad:** Cansude Sayın
- **Öğrenci No:** 250541096
- **Ders:** Nesne Tabanlı Programlama (YMH 219)

using System.Net;
using System.Net.Sockets;

namespace ChatApp
{
    // TcpListener ile bağlantıları kabul eden ve gelen mesajları tüm istemcilere dağıtan sunucu.
    // Tüm işlemler async/await ile yapılır; arayüz donmaz.
    public class ChatSunucu
    {
        private TcpListener? dinleyici;
        private readonly List<BagliIstemci> istemciler = new List<BagliIstemci>();

        public bool Calisiyor { get; private set; }
        public IReadOnlyList<BagliIstemci> Istemciler => istemciler;

        // Arayüzün dinlediği olaylar
        public event Action<string>? Bilgi;              // sunucu kayıtları
        public event Action<Mesaj>? MesajAlindi;         // gelen sohbet mesajları
        public event Action? IstemciListesiDegisti;      // bağlanan/ayrılan istemciler

        // Port kullanımdaysa SocketException fırlatır (arayüz yakalar)
        public void Baslat(int port)
        {
            dinleyici = new TcpListener(IPAddress.Any, port);
            dinleyici.Start();
            Calisiyor = true;
            Bilgi?.Invoke($"Sunucu {port} portunda dinlemeye başladı.");
            _ = BaglantilariKabulEtAsync();
        }

        public void Durdur()
        {
            if (!Calisiyor) return;

            Calisiyor = false;
            dinleyici?.Stop();

            foreach (BagliIstemci istemci in istemciler.ToList())
                istemci.Kapat();
            istemciler.Clear();

            IstemciListesiDegisti?.Invoke();
            Bilgi?.Invoke("Sunucu durduruldu.");
        }

        // Yeni bağlantıları sürekli bekler; her istemci için ayrı bir dinleme döngüsü başlatır
        private async Task BaglantilariKabulEtAsync()
        {
            while (Calisiyor && dinleyici != null)
            {
                try
                {
                    TcpClient tcp = await dinleyici.AcceptTcpClientAsync();
                    _ = IstemciyiDinleAsync(new BagliIstemci(tcp));
                }
                catch (Exception) when (!Calisiyor)
                {
                    break;      // sunucu durdurulduğu için beklenen hata
                }
                catch (SocketException ex)
                {
                    Bilgi?.Invoke($"Bağlantı kabul edilemedi: {ex.Message}");
                }
            }
        }

        // Bir istemciden gelen mesajları okur ve türüne göre işler
        private async Task IstemciyiDinleAsync(BagliIstemci istemci)
        {
            try
            {
                while (Calisiyor)
                {
                    string? satir = await istemci.SatirOkuAsync();
                    if (satir == null) break;                    // istemci bağlantıyı kapattı

                    Mesaj? mesaj = Mesaj.JsondanOku(satir);
                    if (mesaj == null) continue;                 // bozuk veri yok sayılır

                    if (mesaj.Tur == MesajTuru.Katil)
                    {
                        istemci.KullaniciAdi = string.IsNullOrWhiteSpace(mesaj.Gonderen) ? "Misafir" : mesaj.Gonderen.Trim();
                        istemciler.Add(istemci);
                        IstemciListesiDegisti?.Invoke();
                        Bilgi?.Invoke($"{istemci.KullaniciAdi} bağlandı ({istemci.Adres}).");
                        await HerkeseGonderAsync(new Mesaj(MesajTuru.Sistem, "Sunucu", $"{istemci.KullaniciAdi} sohbete katıldı."));
                    }
                    else if (mesaj.Tur == MesajTuru.Sohbet)
                    {
                        mesaj.Gonderen = istemci.KullaniciAdi;   // başkası adına mesaj gönderilemesin
                        mesaj.Zaman = DateTime.Now;
                        MesajAlindi?.Invoke(mesaj);
                        await HerkeseGonderAsync(mesaj);
                    }
                    else if (mesaj.Tur == MesajTuru.Ayril)
                    {
                        break;
                    }
                }
            }
            catch (Exception ex) when (ex is IOException || ex is SocketException || ex is ObjectDisposedException)
            {
                // istemci beklenmedik şekilde koptu (ör. pencere kapatıldı); aşağıda listeden çıkarılır
            }
            finally
            {
                await IstemciyiCikarAsync(istemci);
            }
        }

        private async Task IstemciyiCikarAsync(BagliIstemci istemci)
        {
            istemci.Kapat();
            if (!istemciler.Remove(istemci)) return;     // sohbete katılmadan koptuysa bildirim yapılmaz

            IstemciListesiDegisti?.Invoke();
            Bilgi?.Invoke($"{istemci.KullaniciAdi} ayrıldı.");

            if (Calisiyor)
                await HerkeseGonderAsync(new Mesaj(MesajTuru.Sistem, "Sunucu", $"{istemci.KullaniciAdi} sohbetten ayrıldı."));
        }

        // Mesajı bağlı tüm istemcilere gönderir
        private async Task HerkeseGonderAsync(Mesaj mesaj)
        {
            foreach (BagliIstemci istemci in istemciler.ToList())
            {
                try
                {
                    await istemci.GonderAsync(mesaj);
                }
                catch (Exception ex) when (ex is IOException || ex is SocketException || ex is ObjectDisposedException)
                {
                    // kopmuş istemci; kendi dinleme döngüsünde listeden çıkarılacak
                }
            }
        }
    }
}
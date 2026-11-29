using System.Net.Sockets;
using System.Text;

namespace ChatApp
{
    // TcpClient ile sunucuya bağlanan, mesaj gönderen ve gelen mesajları dinleyen istemci
    public class ChatIstemci
    {
        private TcpClient? tcp;
        private StreamReader? okuyucu;
        private StreamWriter? yazici;

        public bool Bagli { get; private set; }
        public string KullaniciAdi { get; private set; } = "";

        public event Action<Mesaj>? MesajAlindi;
        public event Action<string>? BaglantiKesildi;    // kesilme sebebiyle birlikte

        // Bağlanamazsa SocketException (ya da 5 sn zaman aşımında OperationCanceledException) fırlatır
        public async Task BaglanAsync(string sunucuAdresi, int port, string kullaniciAdi)
        {
            if (Bagli) return;

            tcp = new TcpClient();
            try
            {
                using CancellationTokenSource zamanAsimi = new CancellationTokenSource(TimeSpan.FromSeconds(5));
                await tcp.ConnectAsync(sunucuAdresi, port, zamanAsimi.Token);
            }
            catch
            {
                tcp.Close();
                throw;          // hatayı arayüze ilet
            }

            NetworkStream akis = tcp.GetStream();
            okuyucu = new StreamReader(akis, Encoding.UTF8);
            yazici = new StreamWriter(akis, new UTF8Encoding(false)) { AutoFlush = true };

            KullaniciAdi = kullaniciAdi;
            Bagli = true;

            // Sunucuya kullanıcı adımızı bildir
            await yazici.WriteLineAsync(new Mesaj(MesajTuru.Katil, kullaniciAdi, "").JsonaCevir());

            _ = DinleAsync();
        }

        public async Task GonderAsync(string metin)
        {
            if (!Bagli || yazici == null)
                throw new InvalidOperationException("Sunucuya bağlı değilsiniz.");

            await yazici.WriteLineAsync(new Mesaj(MesajTuru.Sohbet, KullaniciAdi, metin).JsonaCevir());
        }

        public async Task BaglantiyiKesAsync()
        {
            if (!Bagli) return;

            try
            {
                if (yazici != null)
                    await yazici.WriteLineAsync(new Mesaj(MesajTuru.Ayril, KullaniciAdi, "").JsonaCevir());
            }
            catch (Exception ex) when (ex is IOException || ex is SocketException || ex is ObjectDisposedException)
            {
                // bağlantı zaten kopmuşsa yapacak bir şey yok
            }

            Kapat("Bağlantı kesildi.");
        }

        // Sunucudan gelen mesajları sürekli okur
        private async Task DinleAsync()
        {
            try
            {
                while (Bagli && okuyucu != null)
                {
                    string? satir = await okuyucu.ReadLineAsync();
                    if (satir == null)
                    {
                        Kapat("Sunucu bağlantıyı kapattı.");
                        return;
                    }

                    Mesaj? mesaj = Mesaj.JsondanOku(satir);
                    if (mesaj != null)
                        MesajAlindi?.Invoke(mesaj);
                }
            }
            catch (Exception ex) when (ex is IOException || ex is SocketException || ex is ObjectDisposedException)
            {
                if (Bagli)
                    Kapat("Sunucu ile bağlantı koptu.");
            }
        }

        private void Kapat(string sebep)
        {
            if (!Bagli) return;

            Bagli = false;
            tcp?.Close();
            BaglantiKesildi?.Invoke(sebep);
        }
    }
}
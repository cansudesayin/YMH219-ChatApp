using System.Net.Sockets;
using System.Text;

namespace ChatApp
{
    // Sunucuya bağlanmış tek bir istemciyi temsil eder (sunucu tarafında)
    public class BagliIstemci
    {
        private readonly TcpClient tcp;
        private readonly StreamReader okuyucu;
        private readonly StreamWriter yazici;

        public string KullaniciAdi { get; set; } = "(bilinmiyor)";
        public string Adres { get; }
        public DateTime BaglanmaZamani { get; } = DateTime.Now;

        public BagliIstemci(TcpClient tcp)
        {
            this.tcp = tcp;
            NetworkStream akis = tcp.GetStream();
            okuyucu = new StreamReader(akis, Encoding.UTF8);
            yazici = new StreamWriter(akis, new UTF8Encoding(false)) { AutoFlush = true };
            Adres = tcp.Client.RemoteEndPoint?.ToString() ?? "?";
        }

        // İstemciden bir satır (bir mesaj) okur; bağlantı kapandıysa null döner
        public async Task<string?> SatirOkuAsync()
        {
            return await okuyucu.ReadLineAsync();
        }

        public async Task GonderAsync(Mesaj mesaj)
        {
            await yazici.WriteLineAsync(mesaj.JsonaCevir());
        }

        public void Kapat()
        {
            tcp.Close();
        }
    }
}
using System.Text.Json;

namespace ChatApp
{
    public enum MesajTuru
    {
        Katil,      // istemci kullanıcı adıyla sohbete katılır
        Sohbet,     // normal sohbet mesajı
        Ayril,      // istemci bağlantıyı kapattığını bildirir
        Sistem      // sunucunun bilgilendirme mesajı (ör. "Ali sohbete katıldı")
    }

    // Ağ üzerinden gönderilen tek bir mesaj; her mesaj tek satır JSON olarak iletilir
    public class Mesaj
    {
        public MesajTuru Tur { get; set; }
        public string Gonderen { get; set; } = "";
        public string Icerik { get; set; } = "";
        public DateTime Zaman { get; set; } = DateTime.Now;

        public Mesaj()      // JSON'dan nesneye dönüştürme için gerekli
        {
        }

        public Mesaj(MesajTuru tur, string gonderen, string icerik)
        {
            Tur = tur;
            Gonderen = gonderen;
            Icerik = icerik;
            Zaman = DateTime.Now;
        }

        public string JsonaCevir()
        {
            return JsonSerializer.Serialize(this);
        }

        // Bozuk veya eksik veri gelirse null döner; program çökmez
        public static Mesaj? JsondanOku(string satir)
        {
            try
            {
                return JsonSerializer.Deserialize<Mesaj>(satir);
            }
            catch (JsonException)
            {
                return null;
            }
        }

        // Listede görünecek metin, ör. "[14:05:12] Ayşe: Merhaba"
        public string EkranMetni()
        {
            return Tur == MesajTuru.Sohbet
                ? $"[{Zaman:HH:mm:ss}] {Gonderen}: {Icerik}"
                : $"[{Zaman:HH:mm:ss}] *** {Icerik} ***";
        }
    }
}
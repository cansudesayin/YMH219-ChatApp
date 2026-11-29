using System.Net.Sockets;

namespace ChatApp
{
    // Sunucu penceresi: sunucuyu başlatır/durdurur, bağlı istemcileri ve mesajları listeler
    public class SunucuForm : Form
    {
        private readonly ChatSunucu sunucu = new ChatSunucu();

        private readonly NumericUpDown nudPort = new NumericUpDown();
        private readonly Button btnBaslat = new Button();
        private readonly Button btnDurdur = new Button();
        private readonly Label lblDurum = new Label();
        private readonly ListView lvIstemciler = new ListView();
        private readonly ListBox lstKayitlar = new ListBox();

        public SunucuForm()
        {
            Text = "Chat Sunucusu - YMH219";
            ClientSize = new Size(880, 560);
            MinimumSize = new Size(720, 420);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10F);

            // ----- Üst bölüm: port, butonlar ve durum -----
            nudPort.Minimum = 1024;
            nudPort.Maximum = 65535;
            nudPort.Value = 5000;
            nudPort.Width = 90;

            btnBaslat.Text = "▶ Sunucuyu Başlat";
            btnBaslat.AutoSize = true;
            btnBaslat.Click += BtnBaslat_Click;

            btnDurdur.Text = "■ Durdur";
            btnDurdur.AutoSize = true;
            btnDurdur.Click += BtnDurdur_Click;

            lblDurum.AutoSize = false;
            lblDurum.Size = new Size(170, 32);
            lblDurum.TextAlign = ContentAlignment.MiddleCenter;
            lblDurum.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDurum.ForeColor = Color.White;
            lblDurum.Margin = new Padding(12, 3, 3, 3);

            FlowLayoutPanel ust = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
            ust.Controls.Add(new Label { Text = "Port:", AutoSize = true, Margin = new Padding(3, 8, 3, 3) });
            ust.Controls.AddRange(new Control[] { nudPort, btnBaslat, btnDurdur, lblDurum });

            // ----- Bağlı istemciler listesi -----
            lvIstemciler.View = View.Details;
            lvIstemciler.FullRowSelect = true;
            lvIstemciler.GridLines = true;
            lvIstemciler.Dock = DockStyle.Fill;
            lvIstemciler.Columns.Add("Kullanıcı", 120);
            lvIstemciler.Columns.Add("Adres", 140);
            lvIstemciler.Columns.Add("Bağlanma", 80);

            GroupBox grpIstemciler = new GroupBox { Text = "Bağlı İstemciler", Dock = DockStyle.Fill };
            grpIstemciler.Controls.Add(lvIstemciler);

            // ----- Sunucu kayıtları ve mesajlar -----
            lstKayitlar.Dock = DockStyle.Fill;
            lstKayitlar.IntegralHeight = false;
            lstKayitlar.HorizontalScrollbar = true;

            GroupBox grpKayitlar = new GroupBox { Text = "Sunucu Kayıtları ve Mesajlar", Dock = DockStyle.Fill };
            grpKayitlar.Controls.Add(lstKayitlar);

            TableLayoutPanel alt = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            alt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            alt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            alt.Controls.Add(grpIstemciler, 0, 0);
            alt.Controls.Add(grpKayitlar, 1, 0);

            TableLayoutPanel ana = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(8) };
            ana.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            ana.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            ana.Controls.Add(ust, 0, 0);
            ana.Controls.Add(alt, 0, 1);
            Controls.Add(ana);

            // Sunucu olaylarını arayüze bağla
            sunucu.Bilgi += metin => KayitEkle($"[{DateTime.Now:HH:mm:ss}] {metin}");
            sunucu.MesajAlindi += mesaj => KayitEkle(mesaj.EkranMetni());
            sunucu.IstemciListesiDegisti += IstemciListesiniGuncelle;

            FormClosing += (s, e) => sunucu.Durdur();   // pencere kapanınca sunucu da kapansın

            DurumuGuncelle();
        }

        private void BtnBaslat_Click(object? sender, EventArgs e)
        {
            try
            {
                sunucu.Baslat((int)nudPort.Value);
            }
            catch (SocketException ex)
            {
                MessageBox.Show($"Sunucu başlatılamadı. {nudPort.Value} portu başka bir program tarafından kullanılıyor olabilir.\n\nAyrıntı: {ex.Message}",
                                "Bağlantı hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            DurumuGuncelle();
        }

        private void BtnDurdur_Click(object? sender, EventArgs e)
        {
            sunucu.Durdur();
            DurumuGuncelle();
        }

        private void KayitEkle(string metin)
        {
            lstKayitlar.Items.Add(metin);
            lstKayitlar.TopIndex = lstKayitlar.Items.Count - 1;
        }

        private void IstemciListesiniGuncelle()
        {
            lvIstemciler.BeginUpdate();
            lvIstemciler.Items.Clear();
            foreach (BagliIstemci istemci in sunucu.Istemciler)
            {
                lvIstemciler.Items.Add(new ListViewItem(new[]
                {
                    istemci.KullaniciAdi,
                    istemci.Adres,
                    istemci.BaglanmaZamani.ToString("HH:mm:ss")
                }));
            }
            lvIstemciler.EndUpdate();

            Text = $"Chat Sunucusu - YMH219  ({sunucu.Istemciler.Count} istemci)";
        }

        private void DurumuGuncelle()
        {
            bool calisiyor = sunucu.Calisiyor;
            lblDurum.Text = calisiyor ? "● ÇALIŞIYOR" : "○ DURDU";
            lblDurum.BackColor = calisiyor ? Color.SeaGreen : Color.Gray;
            btnBaslat.Enabled = !calisiyor;
            btnDurdur.Enabled = calisiyor;
            nudPort.Enabled = !calisiyor;
        }
    }
}
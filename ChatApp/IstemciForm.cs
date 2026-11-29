using System.Net.Sockets;
using System.Text;

namespace ChatApp
{
    // İstemci penceresi: sunucuya bağlanır, mesaj gönderir ve gelen mesajları zamanıyla gösterir
    public class IstemciForm : Form
    {
        private readonly ChatIstemci istemci = new ChatIstemci();

        private readonly TextBox txtSunucu = new TextBox();
        private readonly NumericUpDown nudPort = new NumericUpDown();
        private readonly TextBox txtKullanici = new TextBox();
        private readonly Button btnBaglan = new Button();
        private readonly Button btnKes = new Button();
        private readonly Label lblDurum = new Label();
        private readonly ListBox lstMesajlar = new ListBox();
        private readonly TextBox txtMesaj = new TextBox();
        private readonly Button btnGonder = new Button();
        private readonly Button btnKaydet = new Button();

        public IstemciForm()
        {
            Text = "Chat İstemcisi - YMH219";
            ClientSize = new Size(820, 520);
            MinimumSize = new Size(700, 380);
            Font = new Font("Segoe UI", 10F);

            // ----- Üst bölüm: bağlantı bilgileri -----
            txtSunucu.Text = "127.0.0.1";
            txtSunucu.Width = 110;

            nudPort.Minimum = 1024;
            nudPort.Maximum = 65535;
            nudPort.Value = 5000;
            nudPort.Width = 75;

            txtKullanici.Width = 120;
            txtKullanici.PlaceholderText = "Kullanıcı adı";

            btnBaglan.Text = "Bağlan";
            btnBaglan.AutoSize = true;
            btnBaglan.Click += BtnBaglan_Click;

            btnKes.Text = "Bağlantıyı Kes";
            btnKes.AutoSize = true;
            btnKes.Click += BtnKes_Click;

            lblDurum.AutoSize = false;
            lblDurum.Size = new Size(140, 32);
            lblDurum.TextAlign = ContentAlignment.MiddleCenter;
            lblDurum.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDurum.ForeColor = Color.White;
            lblDurum.Margin = new Padding(8, 3, 3, 3);

            FlowLayoutPanel ust = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
            ust.Controls.Add(Etiket("Sunucu:"));
            ust.Controls.Add(txtSunucu);
            ust.Controls.Add(Etiket("Port:"));
            ust.Controls.Add(nudPort);
            ust.Controls.Add(Etiket("Ad:"));
            ust.Controls.AddRange(new Control[] { txtKullanici, btnBaglan, btnKes, lblDurum });

            // ----- Mesaj listesi -----
            lstMesajlar.Dock = DockStyle.Fill;
            lstMesajlar.IntegralHeight = false;
            lstMesajlar.HorizontalScrollbar = true;

            // ----- Alt bölüm: mesaj yazma -----
            txtMesaj.Dock = DockStyle.Fill;
            txtMesaj.PlaceholderText = "Mesajınızı yazın ve Enter'a basın...";

            btnGonder.Text = "Gönder";
            btnGonder.AutoSize = true;
            btnGonder.Click += BtnGonder_Click;

            btnKaydet.Text = "Geçmişi Kaydet";
            btnKaydet.AutoSize = true;
            btnKaydet.Click += BtnKaydet_Click;

            TableLayoutPanel altSatir = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, AutoSize = true };
            altSatir.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            altSatir.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            altSatir.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            altSatir.Controls.Add(txtMesaj, 0, 0);
            altSatir.Controls.Add(btnGonder, 1, 0);
            altSatir.Controls.Add(btnKaydet, 2, 0);

            TableLayoutPanel ana = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(8) };
            ana.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            ana.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            ana.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            ana.Controls.Add(ust, 0, 0);
            ana.Controls.Add(lstMesajlar, 0, 1);
            ana.Controls.Add(altSatir, 0, 2);
            Controls.Add(ana);

            AcceptButton = btnGonder;       // Enter tuşu mesajı gönderir

            // İstemci olaylarını arayüze bağla
            istemci.MesajAlindi += mesaj => MesajEkle(mesaj.EkranMetni());
            istemci.BaglantiKesildi += sebep =>
            {
                MesajEkle($"[{DateTime.Now:HH:mm:ss}] *** {sebep} ***");
                DurumuGuncelle();
            };

            FormClosing += (s, e) => _ = istemci.BaglantiyiKesAsync();

            DurumuGuncelle();
        }

        private static Label Etiket(string metin)
        {
            return new Label { Text = metin, AutoSize = true, Margin = new Padding(3, 8, 3, 3) };
        }

        private async void BtnBaglan_Click(object? sender, EventArgs e)
        {
            string ad = txtKullanici.Text.Trim();
            if (ad == "")
            {
                MessageBox.Show("Lütfen bir kullanıcı adı girin.", "Eksik bilgi",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtKullanici.Focus();
                return;
            }

            btnBaglan.Enabled = false;
            lblDurum.Text = "Bağlanıyor...";
            lblDurum.BackColor = Color.DarkOrange;

            try
            {
                await istemci.BaglanAsync(txtSunucu.Text.Trim(), (int)nudPort.Value, ad);
                Text = $"Chat İstemcisi - {ad}";
                txtMesaj.Focus();
            }
            catch (Exception ex) when (ex is SocketException || ex is OperationCanceledException || ex is IOException)
            {
                MessageBox.Show("Sunucuya bağlanılamadı. Sunucunun çalıştığından ve adres ile portun doğru olduğundan emin olun." +
                                $"\n\nAyrıntı: {ex.Message}", "Bağlantı hatası",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            DurumuGuncelle();
        }

        private async void BtnKes_Click(object? sender, EventArgs e)
        {
            await istemci.BaglantiyiKesAsync();
            Text = "Chat İstemcisi - YMH219";
            DurumuGuncelle();
        }

        private async void BtnGonder_Click(object? sender, EventArgs e)
        {
            string metin = txtMesaj.Text.Trim();
            if (metin == "") return;

            try
            {
                await istemci.GonderAsync(metin);
                txtMesaj.Clear();
                txtMesaj.Focus();
            }
            catch (Exception ex) when (ex is IOException || ex is SocketException ||
                                       ex is ObjectDisposedException || ex is InvalidOperationException)
            {
                MessageBox.Show($"Mesaj gönderilemedi:\n{ex.Message}", "Gönderme hatası",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Sohbet geçmişini .txt dosyasına kaydeder
        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            if (lstMesajlar.Items.Count == 0)
            {
                MessageBox.Show("Kaydedilecek mesaj yok.", "Bilgi",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using SaveFileDialog pencere = new SaveFileDialog
            {
                Title = "Sohbet geçmişini kaydet",
                Filter = "Metin dosyası (*.txt)|*.txt",
                FileName = $"sohbet_gecmisi_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
            };
            if (pencere.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                IEnumerable<string> satirlar = lstMesajlar.Items.Cast<object>().Select(x => x.ToString() ?? "");
                File.WriteAllLines(pencere.FileName, satirlar, Encoding.UTF8);
                MesajEkle($"[{DateTime.Now:HH:mm:ss}] *** Geçmiş kaydedildi: {Path.GetFileName(pencere.FileName)} ***");
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show($"Dosya yazılamadı:\n{ex.Message}", "Kaydetme hatası",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MesajEkle(string metin)
        {
            lstMesajlar.Items.Add(metin);
            lstMesajlar.TopIndex = lstMesajlar.Items.Count - 1;
        }

        private void DurumuGuncelle()
        {
            bool bagli = istemci.Bagli;
            lblDurum.Text = bagli ? "● BAĞLI" : "○ BAĞLI DEĞİL";
            lblDurum.BackColor = bagli ? Color.SeaGreen : Color.Gray;

            btnBaglan.Enabled = !bagli;
            btnKes.Enabled = bagli;
            btnGonder.Enabled = bagli;
            txtSunucu.Enabled = !bagli;
            nudPort.Enabled = !bagli;
            txtKullanici.Enabled = !bagli;
        }
    }
}
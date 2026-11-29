namespace ChatApp
{
    // Ana menü: buradan sunucu ve istemci pencereleri açılır.
    // Aynı programdan birden fazla istemci penceresi açılabilir.
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            Text = "Chat Uygulaması - YMH219";
            ClientSize = new Size(460, 320);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10F);

            Label lblBaslik = new Label
            {
                Text = "İstemci-Sunucu Chat Uygulaması",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };

            Button btnSunucu = new Button { Text = "Sunucu Penceresi Aç", Dock = DockStyle.Fill, Margin = new Padding(3, 6, 3, 6) };
            btnSunucu.Click += (s, e) => new SunucuForm().Show();

            Button btnIstemci = new Button { Text = "İstemci Penceresi Aç", Dock = DockStyle.Fill, Margin = new Padding(3, 6, 3, 6) };
            btnIstemci.Click += (s, e) => new IstemciForm().Show();

            Label lblIpucu = new Label
            {
                Text = "Önce sunucuyu başlatın, sonra bir veya birden fazla istemci açın.",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.DimGray
            };

            TableLayoutPanel ana = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Padding = new Padding(20) };
            ana.RowStyles.Add(new RowStyle(SizeType.Percent, 30F));
            ana.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            ana.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            ana.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            ana.Controls.Add(lblBaslik, 0, 0);
            ana.Controls.Add(btnSunucu, 0, 1);
            ana.Controls.Add(btnIstemci, 0, 2);
            ana.Controls.Add(lblIpucu, 0, 3);
            Controls.Add(ana);
        }
    }
}
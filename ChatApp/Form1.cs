namespace ChatApp
{
    // Ana menü: buradan sunucu ve istemci pencereleri açılır
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            Text = "Chat Uygulaması - YMH219";
            ClientSize = new Size(460, 260);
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

            Button btnSunucu = new Button { Text = "Sunucu Penceresi Aç", Dock = DockStyle.Fill };
            btnSunucu.Click += (s, e) => new SunucuForm().Show();

            TableLayoutPanel ana = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(20) };
            ana.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            ana.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            ana.Controls.Add(lblBaslik, 0, 0);
            ana.Controls.Add(btnSunucu, 0, 1);
            Controls.Add(ana);
        }
    }
}
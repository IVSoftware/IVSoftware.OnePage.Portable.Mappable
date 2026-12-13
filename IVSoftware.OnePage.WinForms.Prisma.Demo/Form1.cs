using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
namespace IVSoftware.OnePage.WinForms.Prisma.Demo
{
    public partial class Form1 : Form
    {
        private readonly Bitmap brandImage;

        public Form1()
        {
            InitializeComponent();
            using var stream = typeof(Form1).Assembly.GetManifestResourceStream(
                "IVSoftware.OnePage.WinForms.Prisma.Demo.Resources.onepage.png")
                ?? throw new InvalidOperationException("The OnePage brand image is missing.");
            using var source = Image.FromStream(stream);
            brandImage = new Bitmap(source);
            CreateLandingPage();
        }

        private void CreateLandingPage()
        {
            var page = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(28, 20, 28, 20),
            };
            page.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            page.RowStyles.Add(new RowStyle(SizeType.Percent, 15));
            page.RowStyles.Add(new RowStyle(SizeType.Percent, 70));
            page.RowStyles.Add(new RowStyle(SizeType.Percent, 15));

            var brand = CreateText("ONEPAGE", 11, FontStyle.Bold, 32);
            brand.TextAlign = ContentAlignment.TopLeft;
            page.Controls.Add(brand, 0, 0);

            var welcome = new TableLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                MinimumSize = new Size(300, 0),
                Anchor = AnchorStyles.None,
                ColumnCount = 1,
                RowCount = 4,
                Margin = Padding.Empty,
            };
            welcome.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (var row = 0; row < 4; row++)
            {
                welcome.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            }
            welcome.Controls.Add(new PictureBox
            {
                Image = brandImage,
                SizeMode = PictureBoxSizeMode.Zoom,
                Size = new Size(228, 228),
                Anchor = AnchorStyles.None,
                Margin = new Padding(0, 0, 0, 24),
                AccessibleName = "OnePage logo",
                TabStop = false,
            }, 0, 0);
            var greeting = CreateText("Hello, World.", 24, FontStyle.Bold, 60);
            greeting.AutoSize = true;
            greeting.Dock = DockStyle.None;
            greeting.Anchor = AnchorStyles.None;
            welcome.Controls.Add(greeting, 0, 1);
            var description = CreateText("A fresh start.\nOne page at a time.", 11, FontStyle.Regular, 54);
            description.ForeColor = Color.FromArgb(163, 192, 197);
            welcome.Controls.Add(description, 0, 2);
            welcome.Controls.Add(new Panel
            {
                BackColor = Color.FromArgb(54, 213, 206),
                Size = new Size(44, 3),
                Anchor = AnchorStyles.None,
                Margin = new Padding(0, 18, 0, 0),
            }, 0, 3);
            page.Controls.Add(welcome, 0, 1);

            var footer = CreateText("IVSOFTWARE  /  WINFORMS", 8, FontStyle.Regular, 24);
            footer.ForeColor = Color.FromArgb(163, 192, 197);
            footer.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            page.Controls.Add(footer, 0, 2);
            Controls.Add(page);
        }

        private static Label CreateText(string text, float size, FontStyle style, int height)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI", size, style),
                Size = new Size(300, height),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Margin = Padding.Empty,
                AutoEllipsis = false,
            };
        }

        /// <summary>
        /// Centers the window without changing its designer-owned size.
        /// </summary>
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            var workArea = Screen.FromControl(this).WorkingArea;
            Location = new Point(
                workArea.Left + Math.Max(0, (workArea.Width - Width) / 2),
                workArea.Top + Math.Max(0, (workArea.Height - Height) / 2));
        }
    }
}

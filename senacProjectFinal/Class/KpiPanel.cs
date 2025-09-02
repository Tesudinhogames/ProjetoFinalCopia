using System.Drawing;
using System.Windows.Forms;

namespace senacProjectFinal
{
    public partial class KpiPanel : UserControl
    {
        public KpiPanel()
        {
            InitializeComponent();
        }

        public string Titulo
        {
            get => lblTitulo.Text;
            set => lblTitulo.Text = value;
        }

        public string Valor
        {
            get => lblValor.Text;
            set => lblValor.Text = value;
        }

        public Image Icone
        {
            get => picIcone.Image;
            set => picIcone.Image = value;
        }

        private void InitializeComponent()
        {
            lblValor = new Label();
            lblTitulo = new Label();
            picIcone = new PictureBox();
            SuspendLayout();

            // lblValor
            lblValor.Dock = DockStyle.Fill;
            lblValor.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblValor.ForeColor = Color.White;
            lblValor.TextAlign = ContentAlignment.MiddleCenter;

            // lblTitulo
            lblTitulo.Dock = DockStyle.Bottom;
            lblTitulo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.Silver;
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            lblTitulo.Height = 28;

            // picIcone
            picIcone.Dock = DockStyle.Top;
            picIcone.Height = 40;
            picIcone.SizeMode = PictureBoxSizeMode.Zoom;

            // KpiPanel
            BackColor = Color.FromArgb(50, 50, 50);
            Controls.Add(lblValor);
            Controls.Add(lblTitulo);
            Controls.Add(picIcone);
            Padding = new Padding(5);
            Size = new Size(140, 110);
            Margin = new Padding(10);

            ResumeLayout(false);
        }

        private PictureBox picIcone;
        private Label lblValor;
        private Label lblTitulo;
    }
}

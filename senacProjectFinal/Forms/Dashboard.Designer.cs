using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace senacProjectFinal
{
    partial class Dashboard
    {
        private System.ComponentModel.IContainer components = null;
        private FlowLayoutPanel flpKpis;
        private KpiPanel kpiVendasTotais, kpiProdutos, kpiTicketMedio, kpiClientes, kpiEstoqueBaixo;
        private ComboBox cbPeriodo;
        private Button btnAtualizar;
        private Chart chartVendasMes, chartCategorias;
        private DataGridView dgvEstoqueCritico, dgvUltimasVendas;
        private SplitContainer splitGraficos;
        private Label lblEstoqueCritico, lblUltimasVendas;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            flpKpis = new FlowLayoutPanel();
            kpiVendasTotais = new KpiPanel();
            kpiProdutos = new KpiPanel();
            kpiTicketMedio = new KpiPanel();
            kpiClientes = new KpiPanel();
            kpiEstoqueBaixo = new KpiPanel();
            cbPeriodo = new ComboBox();
            btnAtualizar = new Button();
            splitGraficos = new SplitContainer();
            chartVendasMes = new Chart();
            chartCategorias = new Chart();
            dgvEstoqueCritico = new DataGridView();
            dgvUltimasVendas = new DataGridView();
            lblEstoqueCritico = new Label();
            lblUltimasVendas = new Label();

            SuspendLayout();

            // Form
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(45, 45, 45);
            ClientSize = new Size(1200, 700);
            ForeColor = Color.White;
            Text = "Dashboard";
            Load += Dashboard_Load;

            // flpKpis
            flpKpis.Location = new Point(20, 15);
            flpKpis.Size = new Size(1160, 120);
            flpKpis.BackColor = Color.Transparent;
            flpKpis.WrapContents = false;
            Controls.Add(flpKpis);

            // add KPI panels
            flpKpis.Controls.AddRange(new Control[]
            {
                kpiVendasTotais, kpiProdutos, kpiTicketMedio, kpiClientes, kpiEstoqueBaixo
            });

            // Período
            cbPeriodo.Items.AddRange(new object[] { "Últimos 30 dias", "Trimestre", "Ano" });
            cbPeriodo.SelectedIndex = 0;
            cbPeriodo.Location = new Point(20, 150);
            cbPeriodo.Width = 150;
            Controls.Add(cbPeriodo);

            // Botão Atualizar
            btnAtualizar.Text = "Atualizar";
            btnAtualizar.Location = new Point(180, 148);
            btnAtualizar.Width = 100;
            btnAtualizar.Click += BtnAtualizar_Click;
            Controls.Add(btnAtualizar);

            // splitGraficos
            splitGraficos.Location = new Point(20, 190);
            splitGraficos.Size = new Size(1160, 250);
            splitGraficos.SplitterDistance = 570;
            splitGraficos.BackColor = Color.Transparent;
            splitGraficos.IsSplitterFixed = true;
            Controls.Add(splitGraficos);

            // chartVendasMes
            chartVendasMes.Dock = DockStyle.Fill;
            chartVendasMes.BackColor = Color.FromArgb(30, 30, 30);
            chartVendasMes.ChartAreas.Add(new ChartArea("Área1"));
            chartVendasMes.Legends.Add(new Legend("Legend1") { ForeColor = Color.White });
            splitGraficos.Panel1.Controls.Add(chartVendasMes);

            // chartCategorias
            chartCategorias.Dock = DockStyle.Fill;
            chartCategorias.BackColor = Color.FromArgb(30, 30, 30);
            chartCategorias.ChartAreas.Add(new ChartArea("Área2"));
            chartCategorias.Legends.Add(new Legend("Legend1") { ForeColor = Color.White });
            splitGraficos.Panel2.Controls.Add(chartCategorias);

            // Labels DataGrids
            lblEstoqueCritico.Text = "Produtos com Estoque Crítico";
            lblEstoqueCritico.Location = new Point(20, 460);
            lblEstoqueCritico.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            Controls.Add(lblEstoqueCritico);

            lblUltimasVendas.Text = "Últimas Vendas";
            lblUltimasVendas.Location = new Point(620, 460);
            lblUltimasVendas.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            Controls.Add(lblUltimasVendas);

            // dgvEstoqueCritico
            dgvEstoqueCritico.Location = new Point(20, 490);
            dgvEstoqueCritico.Size = new Size(560, 180);
            dgvEstoqueCritico.BackgroundColor = Color.FromArgb(30, 30, 30);
            dgvEstoqueCritico.ForeColor = Color.White;
            dgvEstoqueCritico.EnableHeadersVisualStyles = false;
            Controls.Add(dgvEstoqueCritico);

            // dgvUltimasVendas
            dgvUltimasVendas.Location = new Point(620, 490);
            dgvUltimasVendas.Size = new Size(560, 180);
            dgvUltimasVendas.BackgroundColor = Color.FromArgb(30, 30, 30);
            dgvUltimasVendas.ForeColor = Color.White;
            dgvUltimasVendas.EnableHeadersVisualStyles = false;
            Controls.Add(dgvUltimasVendas);

            ResumeLayout(false);
        }
    }
}

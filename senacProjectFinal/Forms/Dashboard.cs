using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace senacProjectFinal
{
    public partial class Dashboard : Form
    {
        public Dashboard() => InitializeComponent();

        private void Dashboard_Load(object sender, EventArgs e)
        {
            ConfigurarKpis();
            PopularGraficos();
            PopularGrids();
        }

        private void BtnAtualizar_Click(object sender, EventArgs e)
        {
            // Aqui você pode filtrar por período escolhido
            PopularGraficos();
            PopularGrids();
        }

        #region KPIs

        private void ConfigurarKpis()
        {
            kpiVendasTotais.Titulo = "Total de Vendas";
            kpiProdutos.Titulo = "Produtos Vendidos";
            kpiTicketMedio.Titulo = "Ticket Médio";
            kpiClientes.Titulo = "Clientes";
            kpiEstoqueBaixo.Titulo = "Estoque Crítico";

            

            AtualizarKpiValores();
        }

        private void AtualizarKpiValores()
        {
            // Valores simulados – substitua por consultas de banco de dados
            kpiVendasTotais.Valor = "R$ 18.500";
            kpiProdutos.Valor = "320";
            kpiTicketMedio.Valor = "R$ 57,81";
            kpiClientes.Valor = "128";
            kpiEstoqueBaixo.Valor = "14";
        }

        #endregion

        #region Gráficos

        private void PopularGraficos()
        {
            PopularGraficoVendasMes();
            PopularGraficoCategorias();
        }

        private void PopularGraficoVendasMes()
        {
            chartVendasMes.Series.Clear();
            var serie = new Series("Vendas")
            {
                ChartType = SeriesChartType.Column,
                Color = Color.SteelBlue,
                Font = new Font("Segoe UI", 9F),
                LabelForeColor = Color.White
            };
            // Dados simulados
            serie.Points.AddXY("Jan", 5000);
            serie.Points.AddXY("Fev", 6100);
            serie.Points.AddXY("Mar", 4800);
            serie.Points.AddXY("Abr", 7200);
            serie.Points.AddXY("Mai", 6800);
            chartVendasMes.Series.Add(serie);
        }

        private void PopularGraficoCategorias()
        {
            chartCategorias.Series.Clear();
            var serie = new Series("Categorias")
            {
                ChartType = SeriesChartType.Pie,
                Font = new Font("Segoe UI", 9F),
                LabelForeColor = Color.White
            };
            serie.Points.AddXY("Eletrônicos", 45);
            serie.Points.AddXY("Roupas", 30);
            serie.Points.AddXY("Outros", 25);
            chartCategorias.Series.Add(serie);
        }

        #endregion

        #region Grids

        private void PopularGrids()
        {
            dgvEstoqueCritico.DataSource = GerarTabelaEstoqueCritico();
            dgvUltimasVendas.DataSource = GerarTabelaUltimasVendas();
        }

        private DataTable GerarTabelaEstoqueCritico()
        {
            var dt = new DataTable();
            dt.Columns.Add("Produto");
            dt.Columns.Add("Estoque Atual", typeof(int));
            dt.Columns.Add("Mínimo", typeof(int));

            dt.Rows.Add("Bateria 9V", 3, 10);
            dt.Rows.Add("Cabo HDMI", 5, 12);
            dt.Rows.Add("Teclado Mecânico", 2, 8);
            return dt;
        }

        private DataTable GerarTabelaUltimasVendas()
        {
            var dt = new DataTable();
            dt.Columns.Add("Data", typeof(DateTime));
            dt.Columns.Add("Cliente");
            dt.Columns.Add("Produto");
            dt.Columns.Add("Valor (R$)", typeof(decimal));

            dt.Rows.Add(DateTime.Today, "João Souza", "Mouse Gamer", 129.99m);
            dt.Rows.Add(DateTime.Today.AddDays(-1), "Maria Lima", "Headset", 229.90m);
            dt.Rows.Add(DateTime.Today.AddDays(-2), "Carlos Silva", "Monitor 24\"", 899.00m);
            return dt;
        }

        #endregion
    }
}

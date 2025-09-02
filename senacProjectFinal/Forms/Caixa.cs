using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace senacProjectFinal
{
    public partial class Caixa : Form
    {
        private List<Pedido> pedidos = new List<Pedido>();
        private decimal subtotal = 0;
        private const decimal PRECO_BASE = 12.50m;
        private BackgroundWorker worker = new BackgroundWorker();

        public Caixa()
        {
            InitializeComponent();
            ConfigureBackgroundWorker();
            ApplyModernStyling();
        }

        private void ApplyModernStyling()
        {
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.ResizeRedraw, true);

            // Configurar renderização suave
            dgvPedidos.EnableHeadersVisualStyles = false;
            dgvPedidos.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10, FontStyle.Bold);
            dgvPedidos.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
        }

        private void ConfigureBackgroundWorker()
        {
            worker.WorkerReportsProgress = true;
            worker.DoWork += Worker_DoWork;
            worker.ProgressChanged += Worker_ProgressChanged;
            worker.RunWorkerCompleted += Worker_RunWorkerCompleted;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            base.OnPaintBackground(e);

            // Gradiente suave de fundo
            using (LinearGradientBrush brush = new LinearGradientBrush(
                this.ClientRectangle,
                Color.FromArgb(250, 250, 255),
                Color.FromArgb(240, 240, 250),
                90F))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }

        private void Caixa_Load(object sender, EventArgs e)
        {
            LoadSampleData();
            UpdateCounters();
            SetupAccessibility();
        }

        private void SetupAccessibility()
        {
            btnConfirmar.AccessibleName = "Confirmar pedido";
            txtPesquisa.AccessibleName = "Campo de pesquisa";
            dgvPedidos.AccessibleName = "Lista de pedidos";
        }

        private void LoadSampleData()
        {
            pedidos = new List<Pedido>
            {
                new Pedido(1, "Pizza Calabresa", 2, true, PRECO_BASE),
                new Pedido(2, "Pizza Margherita", 1, false, PRECO_BASE),
                new Pedido(3, "Pizza Frango Catupiry", 3, true, PRECO_BASE * 1.2m),
                new Pedido(4, "Pizza Portuguesa", 1, true, PRECO_BASE * 1.1m),
                new Pedido(5, "Pizza Quatro Queijos", 2, false, PRECO_BASE)
            };

            RefreshDataGrid();
        }

        private void RefreshDataGrid()
        {
            dgvPedidos.Rows.Clear();
            foreach (var pedido in pedidos)
            {
                dgvPedidos.Rows.Add(pedido.Quantidade, pedido.Adicionar);
            }
            dgvPedidos.ClearSelection();
        }

        private void DgvPedidos_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            if (e.ColumnIndex == colAdicionar.Index)
            {
                e.PaintBackground(e.CellBounds, true);
                e.PaintContent(e.CellBounds);

                bool valor = Convert.ToBoolean(e.Value);
                Rectangle rect = new Rectangle(
                    e.CellBounds.X + (e.CellBounds.Width - 20) / 2,
                    e.CellBounds.Y + (e.CellBounds.Height - 20) / 2,
                    20, 20);

                using (Pen pen = new Pen(Color.FromArgb(40, 40, 90), 2))
                {
                    if (valor)
                    {
                        using (SolidBrush brush = new SolidBrush(Color.FromArgb(70, 130, 180)))
                        {
                            e.Graphics.FillRectangle(brush, rect);
                        }
                        e.Graphics.DrawRectangle(pen, rect);
                    }
                    else
                    {
                        e.Graphics.DrawRectangle(pen, rect);
                    }
                }

                e.Handled = true;
            }
        }

        private void DgvPedidos_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (dgvPedidos.CurrentCell.ColumnIndex == colQuantidade.Index)
            {
                TextBox tb = e.Control as TextBox;
                if (tb != null)
                {
                    tb.KeyPress -= QuantidadeTextBox_KeyPress;
                    tb.KeyPress += QuantidadeTextBox_KeyPress;
                }
            }
        }

        private void QuantidadeTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void DgvPedidos_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (e.ColumnIndex == colAdicionar.Index || e.ColumnIndex == colQuantidade.Index)
            {
                bool adicionar = Convert.ToBoolean(dgvPedidos.Rows[e.RowIndex].Cells[colAdicionar.Index].Value);
                int quantidade = 0;
                int.TryParse(dgvPedidos.Rows[e.RowIndex].Cells[colQuantidade.Index].Value?.ToString(), out quantidade);

                pedidos[e.RowIndex].Adicionar = adicionar;
                pedidos[e.RowIndex].Quantidade = quantidade;

                UpdateCounters();
            }
        }

        private void UpdateCounters()
        {
            int totalSelecionados = 0;
            int totalItens = pedidos.Count;
            subtotal = 0;

            foreach (var pedido in pedidos)
            {
                if (pedido.Adicionar)
                {
                    totalSelecionados++;
                    subtotal += pedido.Quantidade * pedido.PrecoUnitario;
                }
            }

            lblTotalSelecionados.Text = $"Itens selecionados: {totalSelecionados}/{totalItens}";
            lblSubtotal.Text = $"Subtotal: R$ {subtotal.ToString("N2")}";
        }

        private void BtnConfirmar_Click(object sender, EventArgs e)
        {
            if (!worker.IsBusy)
            {
                StartOrderProcessing();
            }
        }

        private void StartOrderProcessing()
        {
            int selectedItems = 0;
            foreach (var pedido in pedidos)
            {
                if (pedido.Adicionar) selectedItems++;
            }

            if (selectedItems == 0)
            {
                ShowWarning("Selecione pelo menos um item para confirmar o pedido.");
                return;
            }

            PrepareUIForProcessing();
            worker.RunWorkerAsync();
        }

        private void PrepareUIForProcessing()
        {
            progressBar.Visible = true;
            lblStatus.Text = "Processando pedido...";
            btnConfirmar.Enabled = false;
            dgvPedidos.Enabled = false;
            progressBar.Value = 0;
        }

        private void Worker_DoWork(object sender, DoWorkEventArgs e)
        {
            // Simulação de processamento
            for (int i = 0; i <= 100; i += 10)
            {
                System.Threading.Thread.Sleep(150);
                worker.ReportProgress(i);
            }
        }

        private void Worker_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            progressBar.Value = e.ProgressPercentage;
        }

        private void Worker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            CompleteOrderProcessing();
        }

        private void CompleteOrderProcessing()
        {
            progressBar.Visible = false;
            btnConfirmar.Enabled = true;
            dgvPedidos.Enabled = true;
            lblStatus.Text = "Pedido processado com sucesso!";

            // Resetar seleções após confirmação
            foreach (var pedido in pedidos)
            {
                pedido.Adicionar = false;
            }

            RefreshDataGrid();
            subtotal = 0;
            UpdateCounters();

            ShowSuccess("Pedido confirmado com sucesso!");
        }

        private void BtnPesquisar_Click(object sender, EventArgs e)
        {
            SearchOrder(txtPesquisa.Text.Trim());
        }

        private void SearchOrder(string searchTerm)
        {
            if (string.IsNullOrEmpty(searchTerm))
            {
                dgvPedidos.ClearSelection();
                return;
            }

            bool found = false;
            foreach (DataGridViewRow row in dgvPedidos.Rows)
            {
                if (row.Cells[0].Value.ToString().Equals(searchTerm))
                {
                    row.Selected = true;
                    dgvPedidos.FirstDisplayedScrollingRowIndex = row.Index;
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                ShowInformation("Nenhum pedido encontrado com o termo pesquisado.");
            }
        }

        private void DgvPedidos_KeyDown(object sender, KeyEventArgs e)
        {
            HandleKeyboardShortcuts(e);
        }

        private void HandleKeyboardShortcuts(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && dgvPedidos.CurrentRow != null)
            {
                ToggleCurrentRowSelection();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.F3)
            {
                txtPesquisa.Focus();
                e.Handled = true;
            }
            else if (e.Control && e.KeyCode == Keys.F)
            {
                txtPesquisa.Focus();
                txtPesquisa.SelectAll();
                e.Handled = true;
            }
        }

        private void ToggleCurrentRowSelection()
        {
            int rowIndex = dgvPedidos.CurrentRow.Index;
            bool currentValue = Convert.ToBoolean(dgvPedidos.Rows[rowIndex].Cells[colAdicionar.Index].Value);
            dgvPedidos.Rows[rowIndex].Cells[colAdicionar.Index].Value = !currentValue;
        }

        #region Message Helpers
        private void ShowInformation(string message)
        {
            MessageBox.Show(message, "Informação", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ShowWarning(string message)
        {
            MessageBox.Show(message, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void ShowSuccess(string message)
        {
            MessageBox.Show(message, "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        #endregion
    }

    public class Pedido
    {
        public int Id { get; set; }
        public string Descricao { get; set; }
        public int Quantidade { get; set; }
        public bool Adicionar { get; set; }
        public decimal PrecoUnitario { get; set; }

        public Pedido(int id, string descricao, int quantidade, bool adicionar, decimal precoUnitario)
        {
            Id = id;
            Descricao = descricao;
            Quantidade = quantidade;
            Adicionar = adicionar;
            PrecoUnitario = precoUnitario;
        }
    }
}
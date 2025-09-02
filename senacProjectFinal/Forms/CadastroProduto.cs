using System;
using System.Drawing;
using System.Windows.Forms;

namespace senacProjectFinal
{
    public partial class CadastroProduto : Form
    {
        private readonly formConteiner form;

        public CadastroProduto(formConteiner form)
        {
            InitializeComponent();
            this.form = form;
        }

        private void CadastroProduto_Load(object sender, EventArgs e)
        {
            cbCategoria.Items.AddRange(new object[] { "Eletrônicos", "Móveis", "Vestuário", "Consumíveis" });
            cbCategoria.SelectedIndex = 0;

            cbEmpresa.Items.AddRange(new object[] { "Empresa A", "Empresa B", "Empresa C" });
            cbEmpresa.SelectedIndex = 0;

            picProduto.Click += PicProduto_Click;
        }

        private void PicProduto_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog()
            {
                Filter = "Imagens|*.png;*.jpg;*.jpeg;*.bmp"
            })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    picProduto.Image = Image.FromFile(ofd.FileName);
                }
            }
        }

        private void BtnCadastrarProduto_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            string nome = txtNome.Text.Trim();
            string descricao = txtDescricao.Text.Trim();
            string codBarras = txtCodBarras.Text.Trim();
            string precoCusto = txtPrecoCusto.Text.Trim();
            string precoVenda = txtPrecoVenda.Text.Trim();
            string categoria = cbCategoria.SelectedItem.ToString();
            string empresa = cbEmpresa.SelectedItem.ToString();

            // Aqui pode salvar no banco ou enviar para um DTO

            MessageBox.Show("Produto cadastrado com sucesso!", "Confirmação", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LimparCampos();
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("Preencha o nome do produto.");
                txtNome.Focus();
                return false;
            }

            if (!decimal.TryParse(txtPrecoCusto.Text, out _) || !decimal.TryParse(txtPrecoVenda.Text, out _))
            {
                MessageBox.Show("Preços inválidos.");
                return false;
            }

            return true;
        }

        private void LimparCampos()
        {
            txtNome.Clear();
            txtDescricao.Clear();
            txtCodBarras.Clear();
            txtPrecoCusto.Clear();
            txtPrecoVenda.Clear();
            cbCategoria.SelectedIndex = 0;
            cbEmpresa.SelectedIndex = 0;
            picProduto.Image = null;
        }

        
    }
}

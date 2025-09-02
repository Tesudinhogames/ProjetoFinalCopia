using System.Windows.Forms;

namespace senacProjectFinal
{
    partial class CadastroProduto
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.grpCadastroProduto = new System.Windows.Forms.GroupBox();
            this.lblNome = new System.Windows.Forms.Label();
            this.txtNome = new System.Windows.Forms.TextBox();
            this.lblDescricao = new System.Windows.Forms.Label();
            this.txtDescricao = new System.Windows.Forms.TextBox();
            this.lblCodBarras = new System.Windows.Forms.Label();
            this.txtCodBarras = new System.Windows.Forms.TextBox();
            this.lblPrecoCusto = new System.Windows.Forms.Label();
            this.txtPrecoCusto = new System.Windows.Forms.TextBox();
            this.lblPrecoVenda = new System.Windows.Forms.Label();
            this.txtPrecoVenda = new System.Windows.Forms.TextBox();
            this.lblCategoria = new System.Windows.Forms.Label();
            this.cbCategoria = new System.Windows.Forms.ComboBox();
            this.lblEmpresa = new System.Windows.Forms.Label();
            this.cbEmpresa = new System.Windows.Forms.ComboBox();
            this.lblImagem = new System.Windows.Forms.Label();
            this.picProduto = new System.Windows.Forms.PictureBox();
            this.btnCadastrarProduto = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.grpCadastroProduto.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picProduto)).BeginInit();
            this.SuspendLayout();
            // 
            // grpCadastroProduto
            // 
            this.grpCadastroProduto.Controls.Add(this.label1);
            this.grpCadastroProduto.Controls.Add(this.textBox1);
            this.grpCadastroProduto.Controls.Add(this.lblNome);
            this.grpCadastroProduto.Controls.Add(this.txtNome);
            this.grpCadastroProduto.Controls.Add(this.lblDescricao);
            this.grpCadastroProduto.Controls.Add(this.txtDescricao);
            this.grpCadastroProduto.Controls.Add(this.lblCodBarras);
            this.grpCadastroProduto.Controls.Add(this.txtCodBarras);
            this.grpCadastroProduto.Controls.Add(this.lblPrecoCusto);
            this.grpCadastroProduto.Controls.Add(this.txtPrecoCusto);
            this.grpCadastroProduto.Controls.Add(this.lblPrecoVenda);
            this.grpCadastroProduto.Controls.Add(this.txtPrecoVenda);
            this.grpCadastroProduto.Controls.Add(this.lblCategoria);
            this.grpCadastroProduto.Controls.Add(this.cbCategoria);
            this.grpCadastroProduto.Controls.Add(this.lblEmpresa);
            this.grpCadastroProduto.Controls.Add(this.cbEmpresa);
            this.grpCadastroProduto.Controls.Add(this.lblImagem);
            this.grpCadastroProduto.Controls.Add(this.picProduto);
            this.grpCadastroProduto.Controls.Add(this.btnCadastrarProduto);
            this.grpCadastroProduto.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.grpCadastroProduto.ForeColor = System.Drawing.SystemColors.WindowFrame;
            this.grpCadastroProduto.Location = new System.Drawing.Point(12, 26);
            this.grpCadastroProduto.Name = "grpCadastroProduto";
            this.grpCadastroProduto.Size = new System.Drawing.Size(760, 526);
            this.grpCadastroProduto.TabIndex = 0;
            this.grpCadastroProduto.TabStop = false;
            this.grpCadastroProduto.Text = "Cadastro de Produto";
            // 
            // lblNome
            // 
            this.lblNome.AutoSize = true;
            this.lblNome.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNome.Location = new System.Drawing.Point(20, 40);
            this.lblNome.Name = "lblNome";
            this.lblNome.Size = new System.Drawing.Size(119, 17);
            this.lblNome.TabIndex = 0;
            this.lblNome.Text = "Nome do Produto";
            // 
            // txtNome
            // 
            this.txtNome.Location = new System.Drawing.Point(20, 65);
            this.txtNome.Name = "txtNome";
            this.txtNome.Size = new System.Drawing.Size(300, 29);
            this.txtNome.TabIndex = 1;
            // 
            // lblDescricao
            // 
            this.lblDescricao.AutoSize = true;
            this.lblDescricao.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescricao.Location = new System.Drawing.Point(20, 100);
            this.lblDescricao.Name = "lblDescricao";
            this.lblDescricao.Size = new System.Drawing.Size(67, 17);
            this.lblDescricao.TabIndex = 2;
            this.lblDescricao.Text = "Descrição";
            // 
            // txtDescricao
            // 
            this.txtDescricao.Location = new System.Drawing.Point(20, 125);
            this.txtDescricao.Name = "txtDescricao";
            this.txtDescricao.Size = new System.Drawing.Size(300, 29);
            this.txtDescricao.TabIndex = 3;
            // 
            // lblCodBarras
            // 
            this.lblCodBarras.AutoSize = true;
            this.lblCodBarras.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCodBarras.Location = new System.Drawing.Point(20, 160);
            this.lblCodBarras.Name = "lblCodBarras";
            this.lblCodBarras.Size = new System.Drawing.Size(113, 17);
            this.lblCodBarras.TabIndex = 4;
            this.lblCodBarras.Text = "Código de Barras";
            // 
            // txtCodBarras
            // 
            this.txtCodBarras.Location = new System.Drawing.Point(20, 185);
            this.txtCodBarras.Name = "txtCodBarras";
            this.txtCodBarras.Size = new System.Drawing.Size(300, 29);
            this.txtCodBarras.TabIndex = 5;
            // 
            // lblPrecoCusto
            // 
            this.lblPrecoCusto.AutoSize = true;
            this.lblPrecoCusto.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrecoCusto.Location = new System.Drawing.Point(20, 220);
            this.lblPrecoCusto.Name = "lblPrecoCusto";
            this.lblPrecoCusto.Size = new System.Drawing.Size(100, 17);
            this.lblPrecoCusto.TabIndex = 6;
            this.lblPrecoCusto.Text = "Preço de Custo";
            // 
            // txtPrecoCusto
            // 
            this.txtPrecoCusto.Location = new System.Drawing.Point(20, 245);
            this.txtPrecoCusto.Name = "txtPrecoCusto";
            this.txtPrecoCusto.Size = new System.Drawing.Size(300, 29);
            this.txtPrecoCusto.TabIndex = 7;
            // 
            // lblPrecoVenda
            // 
            this.lblPrecoVenda.AutoSize = true;
            this.lblPrecoVenda.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrecoVenda.Location = new System.Drawing.Point(20, 280);
            this.lblPrecoVenda.Name = "lblPrecoVenda";
            this.lblPrecoVenda.Size = new System.Drawing.Size(103, 17);
            this.lblPrecoVenda.TabIndex = 8;
            this.lblPrecoVenda.Text = "Preço de Venda";
            // 
            // txtPrecoVenda
            // 
            this.txtPrecoVenda.Location = new System.Drawing.Point(20, 305);
            this.txtPrecoVenda.Name = "txtPrecoVenda";
            this.txtPrecoVenda.Size = new System.Drawing.Size(300, 29);
            this.txtPrecoVenda.TabIndex = 9;
            // 
            // lblCategoria
            // 
            this.lblCategoria.AutoSize = true;
            this.lblCategoria.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCategoria.Location = new System.Drawing.Point(20, 340);
            this.lblCategoria.Name = "lblCategoria";
            this.lblCategoria.Size = new System.Drawing.Size(67, 17);
            this.lblCategoria.TabIndex = 10;
            this.lblCategoria.Text = "Categoria";
            // 
            // cbCategoria
            // 
            this.cbCategoria.Location = new System.Drawing.Point(20, 365);
            this.cbCategoria.Name = "cbCategoria";
            this.cbCategoria.Size = new System.Drawing.Size(300, 29);
            this.cbCategoria.TabIndex = 11;
            // 
            // lblEmpresa
            // 
            this.lblEmpresa.AutoSize = true;
            this.lblEmpresa.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmpresa.Location = new System.Drawing.Point(20, 400);
            this.lblEmpresa.Name = "lblEmpresa";
            this.lblEmpresa.Size = new System.Drawing.Size(60, 17);
            this.lblEmpresa.TabIndex = 12;
            this.lblEmpresa.Text = "Empresa";
            // 
            // cbEmpresa
            // 
            this.cbEmpresa.Location = new System.Drawing.Point(20, 425);
            this.cbEmpresa.Name = "cbEmpresa";
            this.cbEmpresa.Size = new System.Drawing.Size(300, 29);
            this.cbEmpresa.TabIndex = 13;
            // 
            // lblImagem
            // 
            this.lblImagem.AutoSize = true;
            this.lblImagem.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblImagem.Location = new System.Drawing.Point(368, 40);
            this.lblImagem.Name = "lblImagem";
            this.lblImagem.Size = new System.Drawing.Size(132, 17);
            this.lblImagem.TabIndex = 14;
            this.lblImagem.Text = "Imagem do Produto";
            // 
            // picProduto
            // 
            this.picProduto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picProduto.Image = global::senacProjectFinal.Properties.Resources.cadeado;
            this.picProduto.Location = new System.Drawing.Point(372, 65);
            this.picProduto.Name = "picProduto";
            this.picProduto.Size = new System.Drawing.Size(320, 209);
            this.picProduto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picProduto.TabIndex = 15;
            this.picProduto.TabStop = false;
            // 
            // btnCadastrarProduto
            // 
            this.btnCadastrarProduto.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.btnCadastrarProduto.FlatAppearance.BorderSize = 0;
            this.btnCadastrarProduto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCadastrarProduto.ForeColor = System.Drawing.SystemColors.Window;
            this.btnCadastrarProduto.Location = new System.Drawing.Point(552, 414);
            this.btnCadastrarProduto.Name = "btnCadastrarProduto";
            this.btnCadastrarProduto.Size = new System.Drawing.Size(140, 40);
            this.btnCadastrarProduto.TabIndex = 16;
            this.btnCadastrarProduto.Text = "Cadastrar";
            this.btnCadastrarProduto.UseVisualStyleBackColor = false;
            this.btnCadastrarProduto.Click += new System.EventHandler(this.BtnCadastrarProduto_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(368, 281);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 17);
            this.label1.TabIndex = 17;
            this.label1.Text = "Descrição";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(372, 305);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(320, 89);
            this.textBox1.TabIndex = 18;
            // 
            // CadastroProduto
            // 
            this.ClientSize = new System.Drawing.Size(784, 561);
            this.Controls.Add(this.grpCadastroProduto);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "CadastroProduto";
            this.Text = "Cadastro de Produto";
            this.Load += new System.EventHandler(this.CadastroProduto_Load);
            this.grpCadastroProduto.ResumeLayout(false);
            this.grpCadastroProduto.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picProduto)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private GroupBox grpCadastroProduto;
        private Label lblNome, lblDescricao, lblCodBarras, lblPrecoCusto, lblPrecoVenda, lblCategoria, lblEmpresa, lblImagem;
        private TextBox txtNome, txtDescricao, txtCodBarras, txtPrecoCusto, txtPrecoVenda;
        private ComboBox cbCategoria, cbEmpresa;
        private PictureBox picProduto;
        private Button btnCadastrarProduto;
        private Label label1;
        private TextBox textBox1;
    }
}

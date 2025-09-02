using MaterialSkin;
using MaterialSkin.Controls;
using senacProjectFinal.Login;
using senacProjectFinal.MySQL;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace senacProjectFinal.Login
{
    public partial class LoginForm : MaterialForm
    {
        private bool senhaVisivel = false;

        public LoginForm()
        {
            InitializeComponent();
            ConfigurarTema();
            ConfigurarEventos();
            AjustarEstiloTextBoxSenha();
        }

        private void ConfigurarTema()
        {
            var materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.AddFormToManage(this);
            
            materialSkinManager.ColorScheme = new ColorScheme(
                Primary.Blue800,
                Primary.Blue900,
                Primary.Blue500,
                Accent.Blue700,
                TextShade.WHITE
            );
        }

        // Método para renderizar um emoji em uma imagem transparente
        // Método para renderizar um emoji em uma imagem transparente
        private Image RenderEmojiToImage(string emoji, int baseSize, Color backColor) // Renomeei 'size' para 'baseSize' para clareza
        {
            // Aumenta o tamanho do bitmap para dar margem ao emoji
            int bmpSize = baseSize + 6; // Adiciona 4 pixels de margem (2 de cada lado)

            Bitmap bmp = new Bitmap(bmpSize, bmpSize, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.FillRectangle(new SolidBrush(backColor), 0, 0, bmpSize, bmpSize); // Preenche o fundo do novo tamanho
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

                // Ajusta o tamanho da fonte para ser um pouco menor que o baseSize,
                // mas o bitmap é maior, dando espaço.
                // Você pode experimentar com 0.7f, 0.8f, etc.
                Font font = new Font("Segoe UI Emoji", baseSize * 0.8f, FontStyle.Regular);

                StringFormat sf = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };

                // Desenha o emoji no centro do bitmap maior
                g.DrawString(emoji, font, Brushes.Black, new RectangleF(0, 0, bmpSize, bmpSize), sf);
            }
            return bmp;
        }


        private void AjustarEstiloTextBoxSenha()
        {
            txtSenha.TrailingIcon = RenderEmojiToImage("🔒", 14, Color.Transparent);
        }

        private void ConfigurarEventos()
        {
            btnEntrar.Click += BtnEntrar_Click;
            linkCadastrar.LinkClicked += LinkCadastrar_LinkClicked;
            txtSenha.TrailingIconClick += TxtSenha_TrailingIconClick;
        }

        private void BtnEntrar_Click(object sender, EventArgs e)
        {
            if (DatabaseHelper.VerificarCredenciais(txtUsuario.Text, txtSenha.Text))
            {
                MessageBox.Show("Login bem-sucedido!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);


                // Cria uma instância do seu formulário principal
                formConteiner formPrincipal = new formConteiner();

                // Exibe o formulário principal
                formPrincipal.Show();

                this.Hide();

            }
            else
            {
                MessageBox.Show("Credenciais inválidas", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LinkCadastrar_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            CadastroForm cadastroForm = new CadastroForm();
            cadastroForm.ShowDialog();
        }

        private void TxtSenha_TrailingIconClick(object sender, EventArgs e)
        {
            ToggleVisibilidadeSenha();
        }

        private void ToggleVisibilidadeSenha()
        {
            senhaVisivel = !senhaVisivel;
            txtSenha.Password = !senhaVisivel;
            txtSenha.TrailingIcon = senhaVisivel ? RenderEmojiToImage("👁️", 14, Color.Transparent) : RenderEmojiToImage("🔒", 14, Color.Transparent);
        }
    }
}

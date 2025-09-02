using MaterialSkin;
using MaterialSkin.Controls;
using senacProjectFinal.MySQL;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace senacProjectFinal.Login
{
    public partial class CadastroForm : MaterialForm
    {
        private bool senhaVisivel = false;
        private bool confirmarSenhaVisivel = false;

        public CadastroForm()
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
            materialSkinManager.Theme = MaterialSkinManager.Themes.LIGHT;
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
            txtConfirmarSenha.TrailingIcon = RenderEmojiToImage("🔒", 14, Color.Transparent);
        }

        private void ConfigurarEventos()
        {
            btnRegistrar.Click += BtnRegistrar_Click;
            txtSenha.TrailingIconClick += TxtSenha_TrailingIconClick;
            txtConfirmarSenha.TrailingIconClick += TxtConfirmarSenha_TrailingIconClick;
        }

        private void BtnRegistrar_Click(object sender, EventArgs e)
        {
            if (txtSenha.Text != txtConfirmarSenha.Text)
            {
                MessageBox.Show("As senhas não coincidem", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (DatabaseHelper.RegistrarUsuario(txtUsuario.Text, txtSenha.Text))
            {
                MessageBox.Show("Cadastro realizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Usuário já existe ou erro no cadastro", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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

        private void TxtConfirmarSenha_TrailingIconClick(object sender, EventArgs e)
        {
            confirmarSenhaVisivel = !confirmarSenhaVisivel;
            txtConfirmarSenha.Password = !confirmarSenhaVisivel;
            txtConfirmarSenha.TrailingIcon = confirmarSenhaVisivel ? RenderEmojiToImage("👁️", 14, Color.Transparent) : RenderEmojiToImage("🔒", 14, Color.Transparent);
        }
    }
}

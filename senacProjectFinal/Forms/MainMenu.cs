using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace senacProjectFinal
{
    public partial class formMenu : Form
    {
        private formConteiner containerForm;
        private bool isSearchFocused = false;

        public formMenu(formConteiner container)
        {
            InitializeComponent();
            containerForm = container;
            InitializeMenu();
            SetupEvents();
        }

        private void InitializeMenu()
        {
            // Configurar cores e estilos
            this.BackColor = Color.FromArgb(30, 30, 40);
            panelSidebar.BackColor = Color.FromArgb(40, 40, 50);
            panelHeader.BackColor = Color.FromArgb(35, 35, 45);
            panelContent.BackColor = Color.FromArgb(30, 30, 40);

            // Configurar placeholder da pesquisa
            searchBox.ForeColor = Color.Silver;
            searchBox.Text = " Pesquisar...";

            // Configurar mensagem de boas-vindas
            lblWelcome.Text = "Bem-vindo, " + Environment.UserName + "!";
        }

        private void SetupEvents()
        {
            // Eventos globais
            this.MouseDown += FormMenu_MouseDown;

            // Eventos de controles
            btnNewCompany.Click += BotaoAddEmpressa_Click;
            searchBox.Enter += SearchBox_Enter;
            searchBox.Leave += SearchBox_Leave;
            searchBox.TextChanged += SearchBox_TextChanged;

            // Eventos dos itens do menu
            menuItemDashboard.Click += MenuItem_Click;
            menuItemCompanies.Click += MenuItem_Click;
            menuItemReports.Click += MenuItem_Click;
            menuItemSettings.Click += MenuItem_Click;
        }

        private void FormMenu_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && containerForm.barraDtarefas2.Visible)
            {
                containerForm.barraDtarefas2.Visible = false;
            }
        }

        private void BotaoAddEmpressa_Click(object sender, EventArgs e)
        {
            formCadasDempresa formCadasEmpresa = new formCadasDempresa();
            formCadasEmpresa.ShowDialog();
        }

        private void SearchBox_Enter(object sender, EventArgs e)
        {
            isSearchFocused = true;
            if (searchBox.Text == " Pesquisar...")
            {
                searchBox.Text = "";
                searchBox.ForeColor = Color.White;
            }
        }

        private void SearchBox_Leave(object sender, EventArgs e)
        {
            isSearchFocused = false;
            if (string.IsNullOrWhiteSpace(searchBox.Text))
            {
                searchBox.Text = " Pesquisar...";
                searchBox.ForeColor = Color.Silver;
            }
        }

        private void SearchBox_TextChanged(object sender, EventArgs e)
        {
            if (isSearchFocused && searchBox.Text != " Pesquisar...")
            {
                // Lógica de pesquisa aqui
                Console.WriteLine("Pesquisando: " + searchBox.Text);
            }
        }

        private void MenuItem_Click(object sender, EventArgs e)
        {
            var button = sender as Button;
            if (button != null)
            {
                // Resetar estilos de todos os botões
                foreach (Control control in sidebarMenuPanel.Controls)
                {
                    if (control is Button btn)
                    {
                        btn.BackColor = Color.Transparent;
                        btn.Font = new Font(btn.Font, FontStyle.Regular);
                    }
                }

                // Destacar item selecionado
                button.BackColor = Color.FromArgb(60, 60, 70);
                button.Font = new Font(button.Font, FontStyle.Bold);

                // Lógica para carregar conteúdo no painel principal
                switch (button.Name)
                {
                    case "menuItemDashboard":
                        LoadDashboardContent();
                        break;
                    case "menuItemCompanies":
                        LoadCompaniesContent();
                        break;
                    case "menuItemReports":
                        LoadReportsContent();
                        break;
                    case "menuItemSettings":
                        LoadSettingsContent();
                        break;
                }
            }
        }

        private void LoadDashboardContent()
        {
            panelContent.Controls.Clear();
            // Carregar conteúdo do dashboard
            lblCategories.Text = "Dashboard";
        }

        private void LoadCompaniesContent()
        {
            panelContent.Controls.Clear();
            // Carregar conteúdo de empresas
            lblCategories.Text = "Empresas";
        }

        private void LoadReportsContent()
        {
            panelContent.Controls.Clear();
            // Carregar conteúdo de relatórios
            lblCategories.Text = "Relatórios";
        }

        private void LoadSettingsContent()
        {
            panelContent.Controls.Clear();
            // Carregar conteúdo de configurações
            lblCategories.Text = "Configurações";
        }
    }
}
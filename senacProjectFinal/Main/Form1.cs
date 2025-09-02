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
    public partial class formConteiner : Form
    {
        public formConteiner()
        {
            InitializeComponent();



            //Abrir janela principal
            formMenu menu = new formMenu(this);
            controladorDform(menu);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            //Abre o painel de barra de tarefas
            if (barraDtarefas2.Visible)
            {
                //Se o painel já estiver visivel, fecha
                barraDtarefas2.Visible = false;
            }
            else
            {
                //Se não estiver visivel, abre
                barraDtarefas2.Visible = true;
            }
           
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            //Reabrir Janela principal
            formMenu menu = new formMenu(this);
            controladorDform(menu);
        }

        //Função que permite os fomularios se comportarem como uma "pagina", sem deixar nenhum formulario aberto após mudar de pagina
        public void controladorDform(Form form)
        {
            // Ve se tem forms abertos se tiver fecha
            foreach (Form child in this.MdiChildren)
            {
                child.Close();
                break;
            }

            //Abre o novo formulário como um filho, e ajusta o tamanho
            form.MdiParent = this;
            form.Dock = DockStyle.Fill;
            form.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Caixa pedidos = new Caixa();
            pedidos.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();  
            dashboard.Show();
        }
    }
}

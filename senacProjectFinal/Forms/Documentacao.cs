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
    public partial class formEmpresa : Form
    {
        //Variavel que permite a troca de formulários, sem uma instancia nova de Form1 aberta
        private formConteiner form;
        // Obriga Form2 ser instanciado com Form1 como parametro
        public formEmpresa(formConteiner form1)
        {
            InitializeComponent();
            form = form1;
        }
    }
}

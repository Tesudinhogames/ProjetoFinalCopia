using System.Drawing;
using System.Windows.Forms;

namespace senacProjectFinal
{
    partial class formConteiner
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(formConteiner));
            this.barraDTarefas = new System.Windows.Forms.Panel();
            this.barraDtarefas2 = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.logo = new System.Windows.Forms.PictureBox();
            this.botaoBarraDTarefas = new System.Windows.Forms.PictureBox();
            this.bindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.button3 = new System.Windows.Forms.Button();
            this.barraDTarefas.SuspendLayout();
            this.barraDtarefas2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.botaoBarraDTarefas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).BeginInit();
            this.SuspendLayout();
            // 
            // barraDTarefas
            // 
            this.barraDTarefas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.barraDTarefas.Controls.Add(this.logo);
            this.barraDTarefas.Controls.Add(this.botaoBarraDTarefas);
            this.barraDTarefas.Dock = System.Windows.Forms.DockStyle.Top;
            this.barraDTarefas.Location = new System.Drawing.Point(0, 0);
            this.barraDTarefas.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.barraDTarefas.Name = "barraDTarefas";
            this.barraDTarefas.Size = new System.Drawing.Size(1819, 82);
            this.barraDTarefas.TabIndex = 1;
            // 
            // barraDtarefas2
            // 
            this.barraDtarefas2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.barraDtarefas2.Controls.Add(this.button3);
            this.barraDtarefas2.Controls.Add(this.button2);
            this.barraDtarefas2.Controls.Add(this.button1);
            this.barraDtarefas2.Dock = System.Windows.Forms.DockStyle.Left;
            this.barraDtarefas2.Location = new System.Drawing.Point(0, 82);
            this.barraDtarefas2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.barraDtarefas2.Name = "barraDtarefas2";
            this.barraDtarefas2.Size = new System.Drawing.Size(433, 840);
            this.barraDtarefas2.TabIndex = 3;
            this.barraDtarefas2.Visible = false;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(16, 89);
            this.button1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(355, 53);
            this.button1.TabIndex = 0;
            this.button1.Text = "🏠 Home";
            this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.button2.ForeColor = System.Drawing.Color.White;
            this.button2.Location = new System.Drawing.Point(16, 150);
            this.button2.Margin = new System.Windows.Forms.Padding(4);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(355, 53);
            this.button2.TabIndex = 1;
            this.button2.Text = "Pedidos";
            this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // logo
            // 
            this.logo.BackColor = System.Drawing.Color.Transparent;
            this.logo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.logo.Image = global::senacProjectFinal.Properties.Resources.testDlogo1Pedrr;
            this.logo.Location = new System.Drawing.Point(84, 10);
            this.logo.Margin = new System.Windows.Forms.Padding(4);
            this.logo.Name = "logo";
            this.logo.Size = new System.Drawing.Size(76, 69);
            this.logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.logo.TabIndex = 1;
            this.logo.TabStop = false;
            this.logo.Click += new System.EventHandler(this.pictureBox2_Click);
            // 
            // botaoBarraDTarefas
            // 
            this.botaoBarraDTarefas.BackColor = System.Drawing.Color.Transparent;
            this.botaoBarraDTarefas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.botaoBarraDTarefas.Image = global::senacProjectFinal.Properties.Resources.barraDtarefas2Pedrr;
            this.botaoBarraDTarefas.Location = new System.Drawing.Point(16, 14);
            this.botaoBarraDTarefas.Margin = new System.Windows.Forms.Padding(4);
            this.botaoBarraDTarefas.Name = "botaoBarraDTarefas";
            this.botaoBarraDTarefas.Size = new System.Drawing.Size(60, 60);
            this.botaoBarraDTarefas.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.botaoBarraDTarefas.TabIndex = 0;
            this.botaoBarraDTarefas.TabStop = false;
            this.botaoBarraDTarefas.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.button3.FlatAppearance.BorderSize = 0;
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.button3.ForeColor = System.Drawing.Color.White;
            this.button3.Location = new System.Drawing.Point(16, 211);
            this.button3.Margin = new System.Windows.Forms.Padding(4);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(355, 53);
            this.button3.TabIndex = 2;
            this.button3.Text = "dashboard";
            this.button3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // formConteiner
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1819, 922);
            this.Controls.Add(this.barraDtarefas2);
            this.Controls.Add(this.barraDTarefas);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.IsMdiContainer = true;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "formConteiner";
            this.Text = "SocieHub";
            this.barraDTarefas.ResumeLayout(false);
            this.barraDtarefas2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.logo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.botaoBarraDTarefas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.BindingSource bindingSource1;
        private System.Windows.Forms.Panel barraDTarefas;
        private System.Windows.Forms.PictureBox logo;
        private System.Windows.Forms.PictureBox botaoBarraDTarefas;
        public Panel barraDtarefas2;
        private Button button1;
        private Button button2;
        private Button button3;
    }
}


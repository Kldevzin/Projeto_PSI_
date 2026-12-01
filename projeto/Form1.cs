using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace projeto
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public struct Dados
        {
            public string Utilizador;
            public string PalavraPasse;
        }

        Dados[] dados = new Dados[10];
        int contador = 0;


        private void txtUtilizador_enter(object sender, EventArgs e)
        {
            if(txtUtilizador.ForeColor == Color.Gray)
            {
                txtUtilizador.Text = "";
                txtUtilizador.ForeColor = Color.Black;
            }
        }

        private void txtUtilizador_leave(object sender, EventArgs e)
        {
            if(txtUtilizador.Text == "")
            {
                txtUtilizador.Text = "Digite o seu utilizador";
                txtUtilizador.ForeColor = Color.Gray;
            }
        }

        private void txtPalavraPasse_enter(object sender, EventArgs e)
        {
            if(txtPalavraPasse.ForeColor == Color.Gray)
            {
                txtPalavraPasse.Text = "";
                txtPalavraPasse.ForeColor = Color.Black;
            }
        }

        private void txtPalavraPasse_leave(object sender, EventArgs e)
        {
            if(txtPalavraPasse.Text == "")
            {
                txtPalavraPasse.Text = "Digite a sua palavra-passe";
                txtPalavraPasse.ForeColor = Color.Gray;
            }
        }

        private void picMostrarSenha_Click(object sender, EventArgs e)
        {
            bool estarEscondida = txtPalavraPasse.PasswordChar != '\0';
            txtPalavraPasse.PasswordChar = estarEscondida ? '\0' : '•';
        }

        private void CriarConta_Click(object sender, EventArgs e)
        {
            CriarConta criarConta = new CriarConta();
            criarConta.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Close();
        }

        private void buttonEntrar_Click(object sender, EventArgs e)
        {
            bool encontrado = false;
            foreach (Dados u in dados)
            {
                if (u.Utilizador == txtUtilizador.Text && u.PalavraPasse == txtPalavraPasse.Text)
                {
                    encontrado = true;
                    break;
                }
            }
            // passar para o formulario de menu 
        }
    }
}

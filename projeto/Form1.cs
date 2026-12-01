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

            txtUtilizador.Text = "Digite o seu utilizador";
            txtUtilizador.ForeColor = Color.Gray;

            txtPalavraPasse.Text = "Digite a sua palavra-passe";
            txtPalavraPasse.ForeColor = Color.Gray;

            txtPalavraPasse.PasswordChar = '\0';
        }

        // variaveis de usuario e palavra passe MAXIMO 10 USUARIOS
        public static string[] utilizador = new string[10];
        public static string[] palavraPasse = new string[10];

        public static int contador = 0;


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
                txtPalavraPasse.PasswordChar = '•';
            }
        }

        private void txtPalavraPasse_leave(object sender, EventArgs e)
        {
            if(txtPalavraPasse.Text == "")
            {
                txtPalavraPasse.Text = "Digite a sua palavra-passe";
                txtPalavraPasse.ForeColor = Color.Gray;
                txtPalavraPasse.PasswordChar = '\0';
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
           for(int i = 0; i < contador; i++)
            {
                if (txtUtilizador.Text == utilizador[i] && txtPalavraPasse.Text == palavraPasse[i])
                {
                    MessageBox.Show("Login bem-sucedido!");
                    return;
                }
            }
            MessageBox.Show("Utilizador ou palavra-passe incorretos.");
        }
    }
}

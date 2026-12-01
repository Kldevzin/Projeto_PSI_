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
    public partial class CriarConta : Form
    {
        public CriarConta()
        {
            InitializeComponent();
        }
         
        Form1 form1 = new Form1();

        private void button_SalvarDados_Click(object sender, EventArgs e)
        {
            if (Form1.contador < 10)
            {
                Form1.utilizador[Form1.contador] = txtUtilizador.Text;
                Form1.palavraPasse[Form1.contador] = txtPalavraPasse.Text;
                Form1.contador++;
                MessageBox.Show("Conta criada com sucesso!");

            }
            else
            {
                MessageBox.Show("Número máximo de contas atingido.");
            }
            form1.Show();
            this.Close();
        }

        private void picMostrarSenha_Click(object sender, EventArgs e)
        {
            bool estarEscondida = txtPalavraPasse.PasswordChar != '\0';
            txtPalavraPasse.PasswordChar = estarEscondida ? '\0' : '•';
        }
    }
}

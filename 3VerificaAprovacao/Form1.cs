using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3VerificaAprovacao
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnVerificar_Click(object sender, EventArgs e)
        {
            double n1, n2;

            n1 = Convert.ToDouble(txtBoxPrimeiraNota.Text);
            n2 = Convert.ToDouble(txtBoxSegundaNota.Text);

            double media = (n1 + n2) / 2;

            if (media >= 6)
            {
                MessageBox.Show($"A média do aluno (a) é: {media} e ele está aprovado!");
            }
            else
            {
                MessageBox.Show($"A média do aluno (a) é:{media} e ele está reprovado!");
            }

        }
    }
}

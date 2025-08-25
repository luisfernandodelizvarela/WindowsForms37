using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ExCalculadora
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSomar_Click(object sender, EventArgs e)
        {
            double n1, n2;

            n1 = Convert.ToDouble(txtBoxPrimeiroNumero.Text);
            n2 = Convert.ToDouble(txtBoxSegundoNumero.Text);

            double soma = n1 + n2;

            MessageBox.Show($"A soma de {n1} + {n2} é: {soma}");

        }

        private void btnSubtrair_Click(object sender, EventArgs e)
        {
            double n1, n2;

            n1 = Convert.ToDouble(txtBoxPrimeiroNumero.Text);
            n2 = Convert.ToDouble(txtBoxSegundoNumero.Text);

            double sub = n1 - n2;

            MessageBox.Show($"O resultado de {n1} - {n2} = {sub}");
        }

        private void btnMultiplicar_Click(object sender, EventArgs e)
        {
            double n1, n2;

            n1 = Convert.ToDouble(txtBoxPrimeiroNumero.Text);
            n2 = Convert.ToDouble(txtBoxSegundoNumero.Text);

            double mul = n1 * n2;

            MessageBox.Show($"O resultado de {n1} * {n2} = {mul}");
        }

        private void btnDividir_Click(object sender, EventArgs e)
        {
            double n1, n2;

            n1 = Convert.ToDouble(txtBoxPrimeiroNumero.Text);
            n2 = Convert.ToDouble(txtBoxSegundoNumero.Text);

            double div = n1 / n2;

            MessageBox.Show($"O resultado de {n1} / {n2} = {div}");
        }
    }
}

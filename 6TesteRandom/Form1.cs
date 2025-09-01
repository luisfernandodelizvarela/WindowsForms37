using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _6TesteRandom
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            //Criar uma instância de Random
            Random r = new Random();

            //Gerou o número aleatório
            //Armazenou na variável valor
            int valor = r.Next();

            //Apresentar
            lblNext.Text = valor.ToString();

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnNextParametro_Click(object sender, EventArgs e)
        {
            int valorMax = Convert.ToInt32(txtBoxNextParametro.Text);

            Random r = new Random();

            int valor = r.Next(valorMax);

            lblNextParametro.Text = valor.ToString();
        }

        private void lblNext_Click(object sender, EventArgs e)
        {

        }

        private void btnIntervalo_Click(object sender, EventArgs e)
        {
            int valorMin = Convert.ToInt32(txtBoxMinValor.Text);
            int valorMax = Convert.ToInt32(txtBoxMaxValor.Text);
            
            Random r = new Random();

            int valor = r.Next(valorMin, valorMax);

            lblResultadoIntervalo.Text = valor.ToString();

        }
    }
}

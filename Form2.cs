using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Projeto_Estrutura_Repetição
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void btnwhile_Click(object sender, EventArgs e)
        {
            int inicio, fim;

            inicio = int.Parse(txtinicio.Text);
            fim = int.Parse(txtfim.Text);

            txtlista.Items.Clear();
            while (inicio <= fim)
            {
                txtlista.Items.Add(inicio);
                inicio++;
            }
        }

        private void btndo_Click(object sender, EventArgs e)
        {
            int inicio, fim;

            inicio = int.Parse(txtinicio.Text);
            fim = int.Parse(txtfim.Text);

            txtlista.Items.Clear();

            do
            {
                txtlista.Items.Add(inicio);
                inicio++;
            }
            while (inicio <= fim);
               
        }

        private void btnfor_Click(object sender, EventArgs e)
        {
            int inicio, fim;

            inicio = int.Parse(txtinicio.Text);
            fim = int.Parse(txtfim.Text);

            txtlista.Items.Clear();

            for(int i = inicio; i <= fim; i++)
            {
                txtlista.Items.Add(i);
            }
        }
    }
}

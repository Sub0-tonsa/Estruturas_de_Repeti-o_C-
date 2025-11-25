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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnwhile_Click(object sender, EventArgs e)
        {
            int i = 0;

            txtlista.Items.Clear();

            while (i <= 20)
            {
                txtlista.Items.Add(i);
                i++;
            }
        }

        private void btndo_Click(object sender, EventArgs e)
        {
            int i = 0;

            txtlista.Items.Clear();

            do
            {
                txtlista.Items.Add(i);
                i++;
            }
            while (i <= 10);

        }

        private void btnfor_Click(object sender, EventArgs e)
        {
            int i;

            txtlista.Items.Clear();

            for (i = 0; i <= 5; i++)
            {
                txtlista.Items.Add(i);
            }

        }
    }
}

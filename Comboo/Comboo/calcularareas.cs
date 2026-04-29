using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Comboo
{
    public partial class calcularareas : Form
    {
        public calcularareas()
        {
            InitializeComponent();
        }

        private void calcularareas_Load(object sender, EventArgs e)
        {
            cmbfigura.Items.Add("Cuadrado");
            cmbfigura.Items.Add("Rectangulo");
            cmbfigura.Items.Add("Triangulo");
        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            double dato1 = Convert.ToDouble(txtdato1.Text);
            double dato2 = Convert.ToDouble(txtdato2.Text);
            double area = 0;

            if (cmbfigura.Text == "Cuadrado")
            {
                area = dato1 * dato1;
            }
            else if (cmbfigura.Text == "Rectangulo")
            {
                area = dato1 * dato2;
            }
            else if (cmbfigura.Text == "Triangulo")
            {
                area = (dato1 * dato2) / 2;
            }

            txtresultado.Text = area.ToString();
        }

        private void btnsalir_Click(object sender, EventArgs e)
        {
            DialogResult r = MessageBox.Show("¿Desea salir?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r == DialogResult.Yes)
            {
                this.Close();
            }   
        }

        private void cmbfigura_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtdato1.Clear();
            txtdato2.Clear();
            txtresultado.Clear();
            txtdato1.Focus();
        }
    }
}

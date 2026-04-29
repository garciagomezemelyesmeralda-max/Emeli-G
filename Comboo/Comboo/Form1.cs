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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbtipo.Items.Add("Dolares a Lempiras");
            cmbtipo.Items.Add("Lempiras a Dolares");
        }

        private void btnconvertir_Click(object sender, EventArgs e)
        {
            double cantidad;
            double resultado;

            cantidad = Convert.ToDouble(txtcantidad.Text);

            if (cmbtipo.Text == "Dolares a Lempiras")
            {
                resultado = cantidad * 26.46;
                txtresultado.Text = resultado + " Lempiras".ToString();
            }

            if (cmbtipo.Text == "Lempiras a Dolares")
            {
                resultado = cantidad / 26.46;
                txtresultado.Text = resultado.ToString("f4") + " Dolares";
            }
        }

        private void btnsalir_Click(object sender, EventArgs e)
        {
            DialogResult r = MessageBox.Show("¿Desea salir?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void cmbtipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtcantidad.Clear();
            txtresultado.Clear();
            txtcantidad.Focus();
        }
    }
}

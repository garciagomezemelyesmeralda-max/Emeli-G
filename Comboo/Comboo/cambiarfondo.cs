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
    public partial class cambiarfondo : Form
    {
        public cambiarfondo()
        {
            InitializeComponent();
        }

        private void cambiarfondo_Load(object sender, EventArgs e)
        {
            cmbcolor.Items.Add("Rojo");
            cmbcolor.Items.Add("Verde");
            cmbcolor.Items.Add("Azul");
        }

        private void cmbcolor_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbcolor.Text == "Rojo")
            {
                this.BackColor = Color.Red;
            }
            else if (cmbcolor.Text == "Verde")
            {
                this.BackColor = Color.Green;
            }
            else if (cmbcolor.Text == "Azul")
            {
                this.BackColor = Color.Blue;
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
    }
}

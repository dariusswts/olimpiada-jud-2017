using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Turism
{
    public partial class GenereazaPoster : Form
    {
        public GenereazaPoster()
        {
            InitializeComponent();
            cmbLocalitate.Items.Add("Constanta");
            cmbLocalitate.Items.Add("Brasov");
            cmbLocalitate.Items.Add("Sibiu");
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void cmbLocalitate_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbImagine.Items.Clear();

            if (cmbLocalitate.Text == "Constanta")
            {
                cmbImagine.Items.Add("Constanta1.jpg");
            }
            if (cmbLocalitate.Text == "Brasov")
            {
                cmbImagine.Items.Add("Brasov1.jpg");
            }
            if (cmbLocalitate.Text == "Sibiu")
            {
                cmbImagine.Items.Add("Sibiu1.jpg");
            }
        }

        private void cmbImagine_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }
    }
}

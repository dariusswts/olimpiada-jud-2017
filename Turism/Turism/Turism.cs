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
    public partial class Turism : Form
    {
        public Turism()
        {
            InitializeComponent();
        }

        private void btnInitializare_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog f = new FolderBrowserDialog();

            if (f.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show("Folder selectat!");
            }
        }

        private void btnPoster_Click(object sender, EventArgs e)
        {
            new GenereazaPoster().ShowDialog();
        }

        private void btnExcursie_Click(object sender, EventArgs e)
        {
            new VizualizareExcursie().ShowDialog();
        }
    }
}

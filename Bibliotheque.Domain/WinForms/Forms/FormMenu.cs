using System;
using System.Windows.Forms;

namespace BibliothequeTP3.WinForms.Forms
{
    public partial class FormMenu : Form
    {
        public FormMenu()
        {
            InitializeComponent();
        }

        private void btnUsagers_Click(object sender, EventArgs e)
        {
            var form = new FormUsagers();
            form.ShowDialog();
        }

        private void btnLivres_Click(object sender, EventArgs e)
        {
            var form = new FormLivres();
            form.ShowDialog();
        }

        private void btnEmprunts_Click(object sender, EventArgs e)
        {
            var form = new FormEmprunts();
            form.ShowDialog();
        }

        private void btnActivites_Click(object sender, EventArgs e)
        {
             // On ouvre la fenêtre des activités
             var form = new FormActivites();
             form.ShowDialog();
        }

        private void btnRapports_Click(object sender, EventArgs e)
        {
            // var form = new FormRapports();
            // form.ShowDialog();
            var form = new FormRapports();
            form.ShowDialog();
        }
    }
}

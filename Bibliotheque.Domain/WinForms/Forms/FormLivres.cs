using System;
using System.Windows.Forms;
using BibliothequeTP3.Data.Context;
using BibliothequeTP3.Data.Repositories;
using BibliothequeTP3.Domain.Entities;
using BibliothequeTP3.Services;

namespace BibliothequeTP3.WinForms.Forms
{
    public partial class FormLivres : Form
    {
        private BibliothequeContext _context;
        private LivreService _livreService;

        public FormLivres()
        {
            InitializeComponent();
            _context = new BibliothequeContext();
            _livreService = new LivreService(new Repository<Livre>(_context));
            
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
        }

        private void FormLivres_Load(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            dgvLivres.DataSource = null;
            dgvLivres.DataSource = _livreService.GetAll();
            if (dgvLivres.Columns["Emprunts"] != null) dgvLivres.Columns["Emprunts"].Visible = false;
            if (dgvLivres.Columns["Evaluations"] != null) dgvLivres.Columns["Evaluations"].Visible = false;
            
            dgvLivres.ClearSelection();
            ClearInputs();
        }

        private void ClearInputs()
        {
            txtTitre.Clear();
            txtAuteur.Clear();
            txtCategorie.Clear();
            numQuantite.Value = 0;
            chkDisponible.Checked = true;
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitre.Text) || string.IsNullOrWhiteSpace(txtAuteur.Text))
            {
                MessageBox.Show("C'est quoi le titre pis c'est qui l'auteur? Faut les mettre.");
                return;
            }

            try
            {
                var l = new Livre
                {
                    Titre = txtTitre.Text,
                    Auteur = txtAuteur.Text,
                    Categorie = txtCategorie.Text,
                    Quantite = (int)numQuantite.Value,
                    EstDisponible = chkDisponible.Checked
                };
                _livreService.Add(l);
                RefreshGrid();
            }
            catch (Exception ex)
            {
                 var msg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                 MessageBox.Show("Ca a pas voulu ajouter le livre: " + msg);
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
             if (dgvLivres.SelectedRows.Count > 0)
            {
                var id = (int)dgvLivres.SelectedRows[0].Cells["LivreId"].Value;
                try
                {
                    var l = _livreService.GetById(id);
                    if (l != null)
                    {
                        l.Titre = txtTitre.Text;
                        l.Auteur = txtAuteur.Text;
                        l.Categorie = txtCategorie.Text;
                        l.Quantite = (int)numQuantite.Value;
                        l.EstDisponible = chkDisponible.Checked;
                        _livreService.Update(l);
                        RefreshGrid();
                    }
                }
                catch (Exception ex)
                {
                     var msg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                     MessageBox.Show("Erreur modification Livre: " + msg);
                }
            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
             if (dgvLivres.SelectedRows.Count > 0)
            {
                var id = (int)dgvLivres.SelectedRows[0].Cells["LivreId"].Value;
                try
                {
                    _livreService.Remove(id);
                    RefreshGrid();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("On peut pas l'enlever... regarde si ya pas des emprunts la-dessus. " + ex.Message);
                }
            }
        }

        private void dgvLivres_SelectionChanged(object sender, EventArgs e)
        {
             if (dgvLivres.SelectedRows.Count > 0)
            {
                 var row = dgvLivres.SelectedRows[0];
                 txtTitre.Text = row.Cells["Titre"].Value?.ToString();
                 txtAuteur.Text = row.Cells["Auteur"].Value?.ToString();
                 txtCategorie.Text = row.Cells["Categorie"].Value?.ToString();
                 if (row.Cells["Quantite"].Value is int val) numQuantite.Value = val;
                 if (row.Cells["EstDisponible"].Value is bool b) chkDisponible.Checked = b;
            }
            else
            {
                ClearInputs();
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _context.Dispose();
            base.OnFormClosed(e);
        }
    }
}

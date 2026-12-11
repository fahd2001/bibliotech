using System;
using System.Windows.Forms;
using BibliothequeTP3.Data.Context;
using BibliothequeTP3.Data.Repositories;
using BibliothequeTP3.Domain.Entities;
using BibliothequeTP3.Services;

namespace BibliothequeTP3.WinForms.Forms
{
    public partial class FormUsagers : Form
    {
        private BibliothequeContext _context;
        private UsagerService _usagerService;

        public FormUsagers()
        {
            InitializeComponent();
            _context = new BibliothequeContext();
            _usagerService = new UsagerService(new Repository<Usager>(_context));
            
            // Pour que l'affichage soit plus clean et que ca se chevauche pas
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
        }

        private void FormUsagers_Load(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            dgvUsagers.DataSource = null;
            dgvUsagers.DataSource = _usagerService.GetAll();
            // On cache les colonnes qui servent a rien ou qui sont pas belles dans la grille
            if (dgvUsagers.Columns["Emprunts"] != null) dgvUsagers.Columns["Emprunts"].Visible = false;
            if (dgvUsagers.Columns["Evaluations"] != null) dgvUsagers.Columns["Evaluations"].Visible = false;
            if (dgvUsagers.Columns["Participations"] != null) dgvUsagers.Columns["Participations"].Visible = false;
            
            // Pour pas que ca selectionne tout seul la premiere ligne
            dgvUsagers.ClearSelection();
            ClearInputs();
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNom.Text) || string.IsNullOrWhiteSpace(txtPrenom.Text)) 
            {
                MessageBox.Show("Faut mettre un nom pis un prenom au moins!");
                return;
            }

            try 
            {
                var u = new Usager
                {
                    Nom = txtNom.Text,
                    Prenom = txtPrenom.Text,
                    Email = txtEmail.Text,
                    Telephone = txtTelephone.Text,
                    EstActif = chkActif.Checked
                };
                _usagerService.Add(u);
                RefreshGrid();
                ClearInputs();
            }
            catch (Exception ex)
            {
                var msg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                MessageBox.Show("Erreur lors de l'ajout: " + msg);
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (dgvUsagers.SelectedRows.Count > 0)
            {
                var id = (int)dgvUsagers.SelectedRows[0].Cells["UsagerId"].Value;
                try
                {
                    var u = _usagerService.GetById(id);
                    if (u != null)
                    {
                         u.Nom = txtNom.Text;
                         u.Prenom = txtPrenom.Text;
                         u.Email = txtEmail.Text;
                         u.Telephone = txtTelephone.Text;
                         u.EstActif = chkActif.Checked;
                         _usagerService.Update(u);
                         RefreshGrid();
                         ClearInputs();
                    }
                }
                catch (Exception ex)
                {
                    var msg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                    MessageBox.Show("Erreur lors de la modification: " + msg);
                }
            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
             if (dgvUsagers.SelectedRows.Count > 0)
            {
                var id = (int)dgvUsagers.SelectedRows[0].Cells["UsagerId"].Value;
                try
                {
                    _usagerService.Remove(id);
                    RefreshGrid();
                    ClearInputs();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur: " + ex.Message + "\nPS: Tu peux pas supprimer quelqu'un qui a encore des livres loues.");
                }
            }
        }

        private void btnCacher_Click(object sender, EventArgs e)
        {
             if (dgvUsagers.SelectedRows.Count > 0)
            {
                try
                {
                    var id = (int)dgvUsagers.SelectedRows[0].Cells["UsagerId"].Value;
                    _usagerService.ToggleActif(id);
                    RefreshGrid();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erreur lors de l'activation/désactivation: " + ex.Message);
                }
            }
        }

        private void dgvUsagers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvUsagers.SelectedRows.Count > 0)
            {
                 var row = dgvUsagers.SelectedRows[0];
                 txtNom.Text = row.Cells["Nom"].Value?.ToString();
                 txtPrenom.Text = row.Cells["Prenom"].Value?.ToString();
                 txtEmail.Text = row.Cells["Email"].Value?.ToString();
                 txtTelephone.Text = row.Cells["Telephone"].Value?.ToString();
                 if (row.Cells["EstActif"].Value is bool val) chkActif.Checked = val;
            }
            else
            {
                ClearInputs();
            }
        }

        private void ClearInputs()
        {
            txtNom.Clear();
            txtPrenom.Clear();
            txtEmail.Clear();
            txtTelephone.Clear();
            chkActif.Checked = true;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _context.Dispose();
            base.OnFormClosed(e);
        }
    }
}

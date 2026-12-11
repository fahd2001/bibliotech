using System;
using System.Linq;
using System.Windows.Forms;
using BibliothequeTP3.Data.Context;
using BibliothequeTP3.Data.Repositories;
using BibliothequeTP3.Domain.Entities;
using BibliothequeTP3.Domain.Enums;
using BibliothequeTP3.Services;
using Microsoft.EntityFrameworkCore;

namespace BibliothequeTP3.WinForms.Forms
{
    public partial class FormActivites : Form
    {
        private BibliothequeContext _context;
        private ActiviteService _activiteService;
        private Repository<Usager> _usagerRepo;
        private Repository<Participation> _participationRepo;

        public FormActivites()
        {
            InitializeComponent();
            _context = new BibliothequeContext();
            var actRepo = new Repository<Activite>(_context);
            _participationRepo = new Repository<Participation>(_context);
            _usagerRepo = new Repository<Usager>(_context);
            // On initialise nos trucs ici pour pas avoir de problemes plus tard
            _activiteService = new ActiviteService(actRepo, _participationRepo, _usagerRepo);
            
            // J'ai mis ca pour que l'affichage chie pas si on change de resolution
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
        }

        private void FormActivites_Load(object sender, EventArgs e)
        {
            // On remplit les listes deroulantes quand la fenetre ouvre
            cmbType.DataSource = Enum.GetValues(typeof(TypeActivite));
            
            cmbUsagers.DisplayMember = "Nom";
            cmbUsagers.ValueMember = "UsagerId";
            cmbUsagers.DataSource = _usagerRepo.GetAll();

            RefreshGrid();
        }

        private void RefreshGrid()
        {
            // On vide pis on remplit la liste des activités
            dgvActivites.DataSource = null;
            dgvActivites.DataSource = _activiteService.GetAll();
            // On veut pas voir la colonne participation dans la grosse liste, ca sert a rien
            if (dgvActivites.Columns["Participations"] != null) dgvActivites.Columns["Participations"].Visible = false;
            
            dgvActivites.ClearSelection();
            ClearInputs();
        }

        private void ClearInputs()
        {
            txtNom.Clear();
            if(cmbType.Items.Count > 0) cmbType.SelectedIndex = 0;
            numCapacite.Value = 0;
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
             if (string.IsNullOrWhiteSpace(txtNom.Text))
            {
                 MessageBox.Show("Faut quand meme mettre un nom pour l'actvité ici!");
                 return;
            }

            try 
            {
                var a = new Activite
                {
                    Nom = txtNom.Text,
                    Type = (TypeActivite)cmbType.SelectedItem,
                    CapaciteMax = (int)numCapacite.Value
                };
                _activiteService.Add(a);
                RefreshGrid();
            }
            catch (Exception ex)
            {
                var msg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                MessageBox.Show("Ya un probleme pour l'ajout de l'activité: " + msg);
            }
        }
        
        private void btnModifier_Click(object sender, EventArgs e)
        {
             if (dgvActivites.SelectedRows.Count > 0)
            {
                var id = (int)dgvActivites.SelectedRows[0].Cells["ActiviteId"].Value;
                try
                {
                    var act = _context.Activites.Find(id);
                    if(act != null) {
                        act.Nom = txtNom.Text;
                        act.Type = (TypeActivite)cmbType.SelectedItem;
                        act.CapaciteMax = (int)numCapacite.Value;
                        _activiteService.Update(act);
                        RefreshGrid();
                    }
                }
                catch (Exception ex)
                {
                    var msg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                    MessageBox.Show("Ca a pas marcher la modification: " + msg);
                }
            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
             if (dgvActivites.SelectedRows.Count > 0)
            {
                try
                {
                    var id = (int)dgvActivites.SelectedRows[0].Cells["ActiviteId"].Value;
                    _activiteService.Remove(id);
                    RefreshGrid();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("On peut pas supprimer ca... regarde si ya pas du monde inscrit dedans. " + ex.Message);
                }
            }
        }

        private void dgvActivites_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvActivites.SelectedRows.Count > 0)
            {
                var row = dgvActivites.SelectedRows[0];
                txtNom.Text = row.Cells["Nom"].Value?.ToString();
                if (row.Cells["Type"].Value is TypeActivite t) cmbType.SelectedItem = t;
                if (row.Cells["CapaciteMax"].Value is int c) numCapacite.Value = c;

                // On prend l'ID de la ligne qu'on a cliquer
                var id = (int)row.Cells["ActiviteId"].Value;
                RefreshParticipations(id);
            }
            else
            {
                ClearInputs();
                dgvParticipations.DataSource = null;
            }
        }

        private void RefreshParticipations(int activiteId)
        {
            // On va chercher le monde qui participe a l'activite
            var parts = _participationRepo.GetQueryable()
                        .Include(p => p.Usager)
                        .Where(p => p.ActiviteId == activiteId)
                        .Select(p => new { p.ParticipationId, p.Usager.Nom, p.Usager.Prenom })
                        .ToList();
            dgvParticipations.DataSource = parts;
        }

        private void btnInscrire_Click(object sender, EventArgs e)
        {
            if (dgvActivites.SelectedRows.Count == 0)
            {
                MessageBox.Show("Oublie pas de choisir une activité dans la grille en haut.");
                return;
            }

            if (cmbUsagers.SelectedValue == null)
            {
                MessageBox.Show("Faut choisir un usager pour l'inscrire.");
                return;
            }

            var actId = (int)dgvActivites.SelectedRows[0].Cells["ActiviteId"].Value;
            var usagerId = (int)cmbUsagers.SelectedValue;

            try
            {
                _activiteService.InscrireUsager(actId, usagerId);
                RefreshParticipations(actId);
                MessageBox.Show("C'est fait, l'usager est inscrit.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDesinscrire_Click(object sender, EventArgs e)
        {
            if (dgvParticipations.SelectedRows.Count == 0)
            {
                MessageBox.Show("Choisi d'abord quelqu'un dans la liste des participants!");
                return;
            }

            // On prend l'ID de la participation (qu'on a mis dans la grille via RefreshParticipations)
            var participationId = (int)dgvParticipations.SelectedRows[0].Cells["ParticipationId"].Value;
            var actId = (int)dgvActivites.SelectedRows[0].Cells["ActiviteId"].Value;

            try
            {
                _activiteService.DesinscrireUsager(participationId);
                RefreshParticipations(actId);
                MessageBox.Show("C'est bon, la personne est desinscrite.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Oups: " + ex.Message);
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _context.Dispose();
            base.OnFormClosed(e);
        }
    }
}

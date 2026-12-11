using System;
using System.Linq;
using System.Windows.Forms;
using BibliothequeTP3.Data.Context;
using BibliothequeTP3.Data.Repositories;
using BibliothequeTP3.Domain.Entities;
using BibliothequeTP3.Services;
using Microsoft.EntityFrameworkCore;

namespace BibliothequeTP3.WinForms.Forms
{
    public partial class FormEmprunts : Form
    {
        private BibliothequeContext _context;
        private EmpruntService _empruntService;
        private UsagerService _usagerService;
        private LivreService _livreService;

        public FormEmprunts()
        {
            InitializeComponent();
            _context = new BibliothequeContext();
            var empruntRepo = new Repository<Emprunt>(_context);
            var livreRepo = new Repository<Livre>(_context);
            var usagerRepo = new Repository<Usager>(_context);
            
            // On lance le service avec tout ce quil a besoin
            _empruntService = new EmpruntService(empruntRepo, livreRepo, usagerRepo);
            _usagerService = new UsagerService(usagerRepo);
            _livreService = new LivreService(livreRepo);
        }

        private void FormEmprunts_Load(object sender, EventArgs e)
        {
            LoadCombos();
            RefreshGrid();
        }

        private void LoadCombos()
        {
            // On load les noms pour que l'usager puisse choisir
            cmbUsagers.DataSource = _usagerService.GetAll();
            cmbUsagers.DisplayMember = "Nom"; // C'est juste le nom pour l'instant parce que c'est simple de meme
            cmbUsagers.ValueMember = "UsagerId";

            cmbLivres.DataSource = _livreService.GetAll();
            cmbLivres.DisplayMember = "Titre";
            cmbLivres.ValueMember = "LivreId";
        }

        private void RefreshGrid()
        {
            // On fait une requete pour avoir les détails comme le nom de l'usager pis le titre du livre sinon on voit juste des ID
            var repo = new Repository<Emprunt>(_context);
            var data = repo.GetQueryable()
                .Include(x => x.Usager)
                .Include(x => x.Livre)
                .Select(x => new 
                { 
                    x.EmpruntId, 
                    Usager_Nom = x.Usager.Nom, 
                    Livre_Titre = x.Livre.Titre, 
                    x.DateEmprunt, 
                    x.DateRetourPrevue, 
                    x.DateRetourEffective, 
                    x.Etat 
                })
                .ToList();

            dgvEmprunts.DataSource = data;
        }

        private void btnEmprunter_Click(object sender, EventArgs e)
        {
            try
            {
                var usagerId = (int)cmbUsagers.SelectedValue;
                var livreId = (int)cmbLivres.SelectedValue;
                _empruntService.CreerEmprunt(usagerId, livreId);
                RefreshGrid();
                MessageBox.Show("C'est bon l'emprunt est créé.");
            }
            catch(Exception ex)
            {
                MessageBox.Show("Erreur: " + ex.Message);
            }
        }

        private void btnRetourner_Click(object sender, EventArgs e)
        {
            if (dgvEmprunts.SelectedRows.Count > 0)
            {
                var id = (int)dgvEmprunts.SelectedRows[0].Cells["EmpruntId"].Value;
                _empruntService.RetournerEmprunt(id);
                RefreshGrid();
            }
        }
        
        private void btnMarquerRetard_Click(object sender, EventArgs e)
        {
            if (dgvEmprunts.SelectedRows.Count > 0)
            {
                var id = (int)dgvEmprunts.SelectedRows[0].Cells["EmpruntId"].Value;
                _empruntService.MarquerEnRetard(id);
                RefreshGrid();
            }
        }

        private void btnEvaluer_Click(object sender, EventArgs e)
        {
            if (dgvEmprunts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Choisi un emprunt avant de vouloir evaluer le livre.");
                return;
            }

            try
            {
                var row = dgvEmprunts.SelectedRows[0];
                var empruntId = (int)row.Cells["EmpruntId"].Value;

                // We need UsagerId and LivreId. We can get them from the context using the EmpruntId.
                var emprunt = _context.Emprunts.Find(empruntId);

                if (emprunt == null)
                {
                    MessageBox.Show("J'trouve pas l'emprunt dans la base de données... bizarre.");
                    return;
                }

                var evaluation = new Evaluation
                {
                    Note = (int)numNote.Value,
                    Commentaire = txtCommentaire.Text,
                    UsagerId = emprunt.UsagerId,
                    LivreId = emprunt.LivreId
                };

                // On le rajoute dans la BD
                _context.Evaluations.Add(evaluation);
                _context.SaveChanges();

                txtCommentaire.Clear();
                numNote.Value = 5;

                MessageBox.Show("Commentaire ajouté merci!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'ajout de l'évaluation : " + ex.Message);
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _context.Dispose();
            base.OnFormClosed(e);
        }
    }
}

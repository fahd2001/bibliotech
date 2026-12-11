using System;
using System.Linq;
using System.Windows.Forms;
using BibliothequeTP3.Data.Context;
using BibliothequeTP3.Data.Repositories;
using BibliothequeTP3.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BibliothequeTP3.WinForms.Forms
{
    public partial class FormRapports : Form
    {
        private BibliothequeContext _context;

        public FormRapports()
        {
            InitializeComponent();
            _context = new BibliothequeContext();
        }

        private void btnEmpruntsParUsager_Click(object sender, EventArgs e)
        {
            // Liste des emprunts par usager
            // On affiche le nom, le nombre de trucs empruntés pis les titres
            
            var report = _context.Usagers
                .Select(u => new 
                {
                    Usager = u.Nom + " " + u.Prenom,
                    NombreEmprunts = u.Emprunts.Count,
                    LivresEmpruntes = string.Join(", ", u.Emprunts.Select(e => e.Livre.Titre))
                })
                .ToList();
            
            dgvRapport.DataSource = report;
            lblTitle.Text = "Emprunts par Usager";
        }

        private void btnParticipationsParActivite_Click(object sender, EventArgs e)
        {
            // Liste du monde inscrit aux activités
             var report = _context.Activites
                .Select(a => new 
                {
                    Activite = a.Nom,
                    Type = a.Type,
                    NombreParticipants = a.Participations.Count,
                    Participants = string.Join(", ", a.Participations.Select(p => p.Usager.Nom))
                })
                .ToList();
                
            dgvRapport.DataSource = report;
            lblTitle.Text = "Participations par Activité";
        }

        private void btnEvaluationsLivres_Click(object sender, EventArgs e)
        {
             // Le rapport pour les notes sur les livres
             var report = _context.Evaluations
                .Include(ev => ev.Livre)
                .Include(ev => ev.Usager)
                .Select(ev => new 
                {
                    Livre = ev.Livre.Titre,
                    Note = ev.Note,
                    Commentaire = ev.Commentaire,
                    Par = ev.Usager.Nom
                })
                .ToList();

            dgvRapport.DataSource = report;
            lblTitle.Text = "Évaluations des Livres";
        }
        
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _context.Dispose();
            base.OnFormClosed(e);
        }
    }
}

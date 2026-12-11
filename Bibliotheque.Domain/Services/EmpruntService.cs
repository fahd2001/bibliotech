using System;
using System.Collections.Generic;
using System.Linq;
using BibliothequeTP3.Data.Repositories;
using BibliothequeTP3.Domain.Entities;
using BibliothequeTP3.Domain.Enums;

namespace BibliothequeTP3.Services
{
    public class EmpruntService
    {
        private readonly Repository<Emprunt> _empruntRepository;
        private readonly Repository<Livre> _livreRepository;
        private readonly Repository<Usager> _usagerRepository;

        public EmpruntService(Repository<Emprunt> empruntRepo, Repository<Livre> livreRepo, Repository<Usager> usagerRepo)
        {
            _empruntRepository = empruntRepo;
            _livreRepository = livreRepo;
            _usagerRepository = usagerRepo;
        }

        public List<Emprunt> GetAll()
        {
            // Faut faire attention ici parce qu'on a besoin des noms des usagers pis des titres des livres
            // Si on fait juste GetAll on aura pas les relations... j'ai réglé ça dans le Repository 
            // ou je le fais d'une autre façon dans la vue pour que ça paraisse bien.
            return _empruntRepository.GetAll();
        }

        public void CreerEmprunt(int usagerId, int livreId)
        {
            var livre = _livreRepository.GetById(livreId);
            var usager = _usagerRepository.GetById(usagerId);

            if (livre == null || usager == null) throw new Exception("Livre ou Usager introuvable.");
            if (livre.Quantite <= 0) throw new Exception("Livre non disponible.");
            if (!usager.EstActif) throw new Exception("Usager inactif.");

            var emprunt = new Emprunt
            {
                LivreId = livreId,
                UsagerId = usagerId,
                DateEmprunt = DateTime.Now,
                DateRetourPrevue = DateTime.Now.AddDays(7), // 7 jours par défaut
                Etat = EtatEmprunt.EnCours
            };

            // On enleve 1 au stock parce que le livre est partie
            livre.Quantite--; 
            // On baisse la quantité de 1 vu qu'on le prête
            
            _livreRepository.Update(livre);
            _empruntRepository.Add(emprunt);
        }

        public void RetournerEmprunt(int empruntId)
        {
            var emprunt = _empruntRepository.GetById(empruntId);
            if (emprunt == null) return;
            if (emprunt.Etat == EtatEmprunt.Retourne) return;

            emprunt.Etat = EtatEmprunt.Retourne;
            emprunt.DateRetourEffective = DateTime.Now;

            // On remet le livre dans l'inventaire
            var livre = _livreRepository.GetById(emprunt.LivreId);
            if (livre != null)
            {
                livre.Quantite++;
                _livreRepository.Update(livre);
            }

            _empruntRepository.Update(emprunt);
        }
        
        public void MarquerEnRetard(int empruntId)
        {
             var emprunt = _empruntRepository.GetById(empruntId);
             if (emprunt != null && emprunt.Etat == EtatEmprunt.EnCours)
             {
                 emprunt.Etat = EtatEmprunt.EnRetard;
                 _empruntRepository.Update(emprunt);
             }
        }
    }
}

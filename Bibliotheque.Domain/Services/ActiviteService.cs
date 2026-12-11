using System;
using System.Collections.Generic;
using System.Linq;
using BibliothequeTP3.Data.Repositories;
using BibliothequeTP3.Domain.Entities;

namespace BibliothequeTP3.Services
{
    public class ActiviteService
    {
        private readonly Repository<Activite> _activiteRepo;
        private readonly Repository<Participation> _participationRepo;
        private readonly Repository<Usager> _usagerRepo;

        public ActiviteService(Repository<Activite> activiteRepo, Repository<Participation> participationRepo, Repository<Usager> usagerRepo)
        {
            _activiteRepo = activiteRepo;
            _participationRepo = participationRepo;
            _usagerRepo = usagerRepo;
        }

        public List<Activite> GetAll() => _activiteRepo.GetAll();
        public void Add(Activite a) => _activiteRepo.Add(a);
        public void Update(Activite a) => _activiteRepo.Update(a); // Petite update simple
        public void Remove(int id)
        {
             var a = _activiteRepo.GetById(id);
             if (a != null) _activiteRepo.Remove(a);
        }

        public void InscrireUsager(int activiteId, int usagerId)
        {
            var activite = _activiteRepo.GetById(activiteId);
            var usager = _usagerRepo.GetById(usagerId);

            if (activite == null || usager == null) throw new Exception("J'trouve pas ce que tu cherches.");
            
            // On check si y'a encore de la place dans l'activité
            var currentParticipations = _participationRepo.Find(p => p.ActiviteId == activiteId);
            if (currentParticipations.Count >= activite.CapaciteMax)
                throw new Exception("Y'a plus de place... c'est plein.");

            // On regarde si l'usager est pas déjà là par hasard
            if (currentParticipations.Any(p => p.UsagerId == usagerId))
                throw new Exception("L'usager est déjà inscrit voyons.");

            var participation = new Participation { ActiviteId = activiteId, UsagerId = usagerId };
            _participationRepo.Add(participation);
        }

        public void DesinscrireUsager(int participationId)
        {
            // On enleve la participation avec son ID
            var participation = _participationRepo.GetById(participationId);
            if (participation != null)
            {
                _participationRepo.Remove(participation);
            }
            else
            {
                throw new Exception("J'trouve pas cette inscription la.");
            }
        }
    }
}

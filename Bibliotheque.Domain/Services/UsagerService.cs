using System.Collections.Generic;
using BibliothequeTP3.Data.Repositories;
using BibliothequeTP3.Domain.Entities;

namespace BibliothequeTP3.Services
{
    public class UsagerService
    {
        private readonly Repository<Usager> _repository;

        public UsagerService(Repository<Usager> repository)
        {
            _repository = repository;
        }

        public List<Usager> GetAll() => _repository.GetAll();

        public Usager GetById(int id) => _repository.GetById(id);

        public void Add(Usager usager)
        {
            _repository.Add(usager);
        }

        public void Update(Usager usager)
        {
            _repository.Update(usager);
        }

        public void Remove(int id)
        {
            var usager = _repository.GetById(id);
            if (usager != null)
            {
                _repository.Remove(usager);
            }
        }

        public void ToggleActif(int id)
        {
            // Ca permet d'activer ou de désactiver un usager sans le supprimer
            var usager = _repository.GetById(id);
            if (usager != null)
            {
                usager.EstActif = !usager.EstActif;
                _repository.Update(usager);
            }
        }
    }
}

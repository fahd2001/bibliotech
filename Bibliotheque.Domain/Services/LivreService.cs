using System.Collections.Generic;
using BibliothequeTP3.Data.Repositories;
using BibliothequeTP3.Domain.Entities;

namespace BibliothequeTP3.Services
{
    public class LivreService
    {
        private readonly Repository<Livre> _repository;

        public LivreService(Repository<Livre> repository)
        {
            _repository = repository;
        }

        public List<Livre> GetAll() => _repository.GetAll();

        public Livre GetById(int id) => _repository.GetById(id);

        public void Add(Livre livre)
        {
            _repository.Add(livre);
        }

        public void Update(Livre livre)
        {
            _repository.Update(livre);
        }

        public void Remove(int id)
        {
            // On l'enlève de la liste si il existe encore
            var livre = _repository.GetById(id);
            if (livre != null)
            {
                _repository.Remove(livre);
            }
        }
    }
}

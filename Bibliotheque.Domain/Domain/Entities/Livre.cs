using System.Collections.Generic;

namespace BibliothequeTP3.Domain.Entities
{
    public class Livre
    {
        public int LivreId { get; set; }
        public string Titre { get; set; }
        public string Auteur { get; set; }
        public string Categorie { get; set; }
        public int Quantite { get; set; }
        
        // On regarde si le livre est dispo ou non.
        // On peut changer ca manuellement si on veut mais normalement si y'en reste un, c'est bon.
        public bool EstDisponible { get; set; } = true; 

        public ICollection<Emprunt> Emprunts { get; set; } = new List<Emprunt>();
        public ICollection<Evaluation> Evaluations { get; set; } = new List<Evaluation>();
    }
}

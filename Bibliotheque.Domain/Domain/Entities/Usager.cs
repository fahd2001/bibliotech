using System.Collections.Generic;

namespace BibliothequeTP3.Domain.Entities
{
    public class Usager
    {
        public int UsagerId { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Email { get; set; }
        public string Telephone { get; set; }
        public bool EstActif { get; set; }

        public ICollection<Emprunt> Emprunts { get; set; } = new List<Emprunt>();
        public ICollection<Evaluation> Evaluations { get; set; } = new List<Evaluation>();
        public ICollection<Participation> Participations { get; set; } = new List<Participation>();
    }
}
// C'est ma classe Usager avec tout ce quil faut dedans

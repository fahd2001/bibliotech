using System;
using BibliothequeTP3.Domain.Enums;

namespace BibliothequeTP3.Domain.Entities
{
    public class Emprunt
    {
        public int EmpruntId { get; set; }

        public int LivreId { get; set; }
        public Livre Livre { get; set; }

        public int UsagerId { get; set; }
        public Usager Usager { get; set; }

        public DateTime DateEmprunt { get; set; }
        public DateTime DateRetourPrevue { get; set; }
        public DateTime? DateRetourEffective { get; set; }

        public EtatEmprunt Etat { get; set; }
    }
}

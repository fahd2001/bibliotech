using System.Collections.Generic;
using BibliothequeTP3.Domain.Enums;

namespace BibliothequeTP3.Domain.Entities
{
    public class Activite
    {
        public int ActiviteId { get; set; }
        public string Nom { get; set; }
        public TypeActivite Type { get; set; }
        public int CapaciteMax { get; set; }

        public ICollection<Participation> Participations { get; set; } = new List<Participation>();
    }
}

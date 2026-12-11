namespace BibliothequeTP3.Domain.Entities
{
    public class Participation
    {
        public int ParticipationId { get; set; }

        public int UsagerId { get; set; }
        public Usager Usager { get; set; }

        public int ActiviteId { get; set; }
        public Activite Activite { get; set; }
    }
}

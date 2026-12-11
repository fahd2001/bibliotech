namespace BibliothequeTP3.Domain.Entities
{
    public class Evaluation
    {
        public int EvaluationId { get; set; }
        public int Note { get; set; }
        public string Commentaire { get; set; }

        public int LivreId { get; set; }
        public Livre Livre { get; set; }

        public int UsagerId { get; set; }
        public Usager Usager { get; set; }
    }
}

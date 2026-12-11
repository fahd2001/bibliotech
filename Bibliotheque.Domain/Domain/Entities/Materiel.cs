namespace BibliothequeTP3.Domain.Entities
{
    public class Materiel
    {
        public int MaterielId { get; set; }
        public string Nom { get; set; }
        public string Etat { get; set; } // Bon, Moyen, Mauvais, etc.
    }
}

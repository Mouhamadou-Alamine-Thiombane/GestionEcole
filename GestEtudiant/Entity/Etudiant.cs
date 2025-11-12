namespace GestEtudiant.Entity
{
    public class Etudiant
    {
        private static int compteur = 0;

        public int Id { get; private set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }

        public Etudiant(string nom, string prenom)
        {
            compteur++;
            Id = compteur;
            Nom = nom;
            Prenom = prenom;
        }

        public override string ToString()
        {
            return $"[{Id}] {Prenom} {Nom}";
        }
    }
}

namespace GestEtudiant.Entity
{
    public class Note
    {
        public Etudiant Etudiant { get; set; }
        public double Valeur { get; set; }

        public string Appreciation
        {
            get
            {
                if (Valeur >= 16) return "Excellent";
                else if (Valeur >= 14) return "Très bien";
                else if (Valeur >= 12) return "Bien";
                else if (Valeur >= 10) return "Passable";
                else return "Insuffisant";
            }
        }

        public override string ToString()
        {
            return $"{Etudiant.Prenom} {Etudiant.Nom} : {Valeur}/20 ({Appreciation})";
        }
    }
}

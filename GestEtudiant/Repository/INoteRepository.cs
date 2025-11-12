using GestEtudiant.Entity;
using System.Collections.Generic;

namespace GestionEcole.Repository
{
    public interface INoteRepository
    {
        void Ajouter(Note n);
        List<Note> ListerParEtudiant(Etudiant e);
        double MoyenneClasse();
        Etudiant MeilleurEtudiant();
    }
}

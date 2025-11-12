using GestEtudiant.Entity;
using System.Collections.Generic;

namespace GestionEcole.Service
{
    public interface INoteService
    {
        void AjouterNote(Etudiant e, double valeur);
        List<Note> ListerNotes(Etudiant e);
        double MoyenneClasse();
        Etudiant MeilleurEtudiant();
    }
}

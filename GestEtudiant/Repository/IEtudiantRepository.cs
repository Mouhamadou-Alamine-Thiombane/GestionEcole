using GestEtudiant.Entity;
using System.Collections.Generic;

namespace GestionEcole.Repository
{
    public interface IEtudiantRepository
    {
        void Ajouter(Etudiant e);
        List<Etudiant> Lister();
        Etudiant RechercherParId(int id);
        void Supprimer(int id);
    }
}

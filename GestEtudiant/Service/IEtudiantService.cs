using GestEtudiant.Entity;
using System.Collections.Generic;

namespace GestionEcole.Service
{
    public interface IEtudiantService
    {
        void AjouterEtudiant(string nom, string prenom);
        List<Etudiant> ListerEtudiants();
        Etudiant Rechercher(int id);
        void SupprimerEtudiant(int id);
    }
}

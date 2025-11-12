using GestEtudiant.Entity;
using System.Collections.Generic;
using System.Linq;

namespace GestionEcole.Repository.Impl
{
    public class EtudiantRepository : IEtudiantRepository
    {
        private List<Etudiant> _etudiants = new();

        public void Ajouter(Etudiant e) => _etudiants.Add(e);

        public List<Etudiant> Lister() => _etudiants;

        public Etudiant RechercherParId(int id) => _etudiants.FirstOrDefault(e => e.Id == id);

        public void Supprimer(int id)
        {
            var e = RechercherParId(id);
            if (e != null)
                _etudiants.Remove(e);
        }
    }
}

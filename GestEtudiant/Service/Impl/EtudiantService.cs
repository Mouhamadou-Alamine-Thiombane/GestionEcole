using GestEtudiant.Entity;
using GestEtudiant.Repository;
using 

namespace GestionEcole.Service.Impl
{
    public class EtudiantService : IEtudiantService
    {
        private readonly IEtudiantRepository _repo;

        public EtudiantService(IEtudiantRepository repo)
        {
            _repo = repo;
        }

        public void AjouterEtudiant(string nom, string prenom)
        {
            var e = new Etudiant(nom, prenom);
            _repo.Ajouter(e);
        }

        public List<Etudiant> ListerEtudiants() => _repo.Lister();

        public Etudiant Rechercher(int id) => _repo.RechercherParId(id);

        public void SupprimerEtudiant(int id) => _repo.Supprimer(id);
    }
}

using GestEtudiant.Entity;
using GestEtudiant.Repository;
using System.Collections.Generic;

namespace GestionEcole.Service.Impl
{
    public class NoteService : INoteService
    {
        private readonly INoteRepository _repo;

        public NoteService(INoteRepository repo)
        {
            _repo = repo;
        }

        public void AjouterNote(Etudiant e, double valeur)
        {
            var n = new Note { Etudiant = e, Valeur = valeur };
            _repo.Ajouter(n);
        }

        public List<Note> ListerNotes(Etudiant e) => _repo.ListerParEtudiant(e);

        public double MoyenneClasse() => _repo.MoyenneClasse();

        public Etudiant MeilleurEtudiant() => _repo.MeilleurEtudiant();
    }
}

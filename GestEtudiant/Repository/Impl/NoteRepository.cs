using GestEtudiant.Entity;
using System.Collections.Generic;
using System.Linq;

namespace GestionEcole.Repository.Impl
{
    public class NoteRepository : INoteRepository
    {
        private List<Note> _notes = new();

        public void Ajouter(Note n) => _notes.Add(n);

        public List<Note> ListerParEtudiant(Etudiant e)
            => _notes.Where(n => n.Etudiant.Id == e.Id).ToList();

        public double MoyenneClasse()
            => _notes.Count == 0 ? 0 : _notes.Average(n => n.Valeur);

        public Etudiant MeilleurEtudiant()
        {
            if (_notes.Count == 0) return null;

            return _notes
                .GroupBy(n => n.Etudiant)
                .Select(g => new { Etudiant = g.Key, Moy = g.Average(n => n.Valeur) })
                .OrderByDescending(x => x.Moy)
                .First().Etudiant;
        }
    }
}

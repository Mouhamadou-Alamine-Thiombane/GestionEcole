// See https://aka.ms/new-console-template for more information
using GestionEcole.Repository;
using GestionEcole.Repository.Impl;
using GestionEcole.Service;
using GestionEcole.Service.Impl;
using GestionEcole.Views;

namespace GestionEcole
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Repositories
            IEtudiantRepository etuRepo = new EtudiantRepository();
            INoteRepository noteRepo = new NoteRepository();

            // Services
            IEtudiantService etuService = new EtudiantService(etuRepo);
            INoteService noteService = new NoteService(noteRepo);

            // View
            ConsoleView view = new ConsoleView(etuService, noteService);
            view.AfficherMenu();
        }
    }
}


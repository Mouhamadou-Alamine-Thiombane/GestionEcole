using GestionEcole.Service;
using GestEtudiant.Entity;
using System;


namespace GestionEcole.Views
{
    public class ConsoleView
    {
        private readonly IEtudiantService _etudiantService;
        private readonly INoteService _noteService;

        public ConsoleView(IEtudiantService etudiantService, INoteService noteService)
        {
            _etudiantService = etudiantService;
            _noteService = noteService;
        }

        public void AfficherMenu()
        {
            int choix;
            do
            {
                Console.WriteLine("\n=== MENU GESTION DES ETUDIANTS ===");
                Console.WriteLine("1. Ajouter un étudiant");
                Console.WriteLine("2. Afficher les étudiants");
                Console.WriteLine("3. Ajouter une note à un étudiant");
                Console.WriteLine("4. Afficher les notes d’un étudiant avec appréciation");
                Console.WriteLine("5. Supprimer un étudiant");
                Console.WriteLine("6. Afficher le meilleur étudiant");
                Console.WriteLine("7. Afficher la moyenne de la classe");
                Console.WriteLine("8. Quitter");

                Console.Write("\nVotre choix : ");
                int.TryParse(Console.ReadLine(), out choix);

                switch (choix)
                {
                    case 1:
                        Console.Write("Nom : ");
                        string nom = Console.ReadLine();
                        Console.Write("Prénom : ");
                        string prenom = Console.ReadLine();
                        _etudiantService.AjouterEtudiant(nom, prenom);
                        Console.WriteLine("Étudiant ajouté !");
                        break;

                    case 2:
                        Console.WriteLine("\nListe des étudiants :");
                        foreach (var e in _etudiantService.ListerEtudiants())
                            Console.WriteLine(e);
                        break;

                    case 3:
                        Console.Write("ID de l’étudiant : ");
                        int id = int.Parse(Console.ReadLine());
                        var etu = _etudiantService.Rechercher(id);
                        if (etu == null) Console.WriteLine("Étudiant introuvable !");
                        else
                        {
                            Console.Write("Note (sur 20) : ");
                            double valeur = double.Parse(Console.ReadLine());
                            _noteService.AjouterNote(etu, valeur);
                            Console.WriteLine("Note ajoutée !");
                        }
                        break;

                    case 4:
                        Console.Write("ID de l’étudiant : ");
                        id = int.Parse(Console.ReadLine());
                        etu = _etudiantService.Rechercher(id);
                        if (etu == null) Console.WriteLine("Étudiant introuvable !");
                        else
                        {
                            var notes = _noteService.ListerNotes(etu);
                            if (notes.Count == 0) Console.WriteLine("Aucune note !");
                            else foreach (var n in notes) Console.WriteLine(n);
                        }
                        break;

                    case 5:
                        Console.Write("ID de l’étudiant à supprimer : ");
                        id = int.Parse(Console.ReadLine());
                        _etudiantService.SupprimerEtudiant(id);
                        Console.WriteLine("Étudiant supprimé !");
                        break;

                    case 6:
                        var meilleur = _noteService.MeilleurEtudiant();
                        if (meilleur == null) Console.WriteLine("Aucune note enregistrée !");
                        else Console.WriteLine($"Meilleur étudiant : {meilleur}");
                        break;

                    case 7:
                        Console.WriteLine($"Moyenne de la classe : {_noteService.MoyenneClasse():0.00}/20");
                        break;

                    case 8:
                        Console.WriteLine("Au revoir !");
                        break;

                    default:
                        Console.WriteLine("Choix invalide !");
                        break;
                }

            } while (choix != 8);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HNI_TPmoyennes
{
    class Eleve
    {
        public string prenom;
        public string nom;
        private int NombreDeNotes;
        private  Dictionary<int, List<float>> DictionnaireNotes = new();

        public Eleve(string Prenom, string Nom)
        {
            prenom = Prenom;
            nom = Nom.ToUpper();
        }

        public void ajouterNote(Note notematiere)
        {
            if (NombreDeNotes <= 200)
            {
                if (!DictionnaireNotes.TryGetValue(notematiere.matiere, out List<float>? value))
                {
                    value = new List<float>();
                    DictionnaireNotes[notematiere.matiere] = value;
                }

                value.Add(notematiere.note);
                NombreDeNotes = NombreDeNotes + 1;
            }
            else
            {
                Console.WriteLine("Nombre maximal de notes atteint pour l'élève " + prenom + " " + nom + ".");
            }
        }

        public double moyenneMatiere(int matiere)
        {
            double moyenne = 0;
            List<float>  ListeNotes = DictionnaireNotes[matiere];
            int N = ListeNotes.Count; // Nombre de notes pour la matière correspondante
            for (int i = 0; i < N; i++) 
            {
                moyenne = moyenne + ListeNotes[i];
            }
            moyenne = moyenne / N; // En particulier,
                                   // Si l'élève n'a aucune note dans une matière donnée, sa moyenne est 0.
            return Math.Truncate(moyenne * 100) / 100;
        }

        public double moyenneGeneral()
        {
            double moyenne = 0;
            int M = DictionnaireNotes.Count;  // Nombre de matières de l'élève

            for (int i = 0; i < M; i++)
            {
                moyenne = moyenne + moyenneMatiere(i);
            }
            moyenne = moyenne / M;
            return Math.Truncate(moyenne * 100) / 100;
        }

    }
}

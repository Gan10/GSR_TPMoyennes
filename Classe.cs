using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HNI_TPmoyennes
{
    class Classe
    {
        public string nomClasse;
        public Classe(string nomclasse)
        {
            nomClasse = nomclasse;
        }
        public List<string> matieres = new();

        public List<Eleve> eleves = new();

        public void ajouterMatiere(string matiere)
        {
            if (matieres.Count <= 10)
            {
                matieres.Add(matiere);
            }
            else
            {
                Console.WriteLine("Nombre maximum de matière pour la classe " + nomClasse + " atteint.");
            }

        }
        public void ajouterEleve(string Prenom , string Nom)
        {
            if (eleves.Count <= 30)
            {
                Eleve eleve = new(Prenom, Nom);
                eleves.Add(eleve);
            }
            else
            {
                Console.WriteLine("Nombre maximum d'élèves pour la classe " + nomClasse + " atteint.");
            }
        }

        public double moyenneMatiere(int matiere)
        {
            double moyenne = 0;   // double plutôt que float pour éviter de propager des erreurs d'approximation
            int N = eleves.Count; //Nombre d'élèves dans la classe
            for (int i = 0; i < N; i++)
            {
                moyenne = moyenne + eleves[i].moyenneMatiere(matiere);
            }
            moyenne = moyenne / N;
            return Math.Truncate(moyenne * 100) / 100;
        }

        public double moyenneGeneral()
        {
            double moyenne = 0;
            int M = matieres.Count; //Nombre de matières dans la classe
            for (int i = 0; i < M; i++)
            {
                moyenne = moyenne + moyenneMatiere(i);
            }
            moyenne = moyenne / M;
            return Math.Truncate(moyenne * 100) / 100;
        }

    }
}

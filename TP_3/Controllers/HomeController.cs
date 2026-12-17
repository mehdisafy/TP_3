
using System.Web.Mvc;

namespace TP_3.Controllers
{
    public class HomeController : Controller
    {

        public string Carre(int nombre)
        {
            int resultat = nombre * nombre;

            return "Le carré de " + nombre +
                   " est : " + resultat;
        }

        public string DateActuelle()
        {
            return "Date actuelle : " +
                   System.DateTime.Now.ToString("dd/MM/yyyy");
        }

        public string Index()
        {
            return "Hello World, bienvenue dans ASP.NET MVC !";
        }

        public string Bonjour(string nom)
        {
            return "Bonjour " + nom + " !";
        }

        public string Calculatrice(int a, int b, string operation)
        {
            switch (operation.ToLower())
            {
                case "addition":
                    return "Résultat : " + (a + b);

                case "soustraction":
                    return "Résultat : " + (a - b);

                case "multiplication":
                    return "Résultat : " + (a * b);

                case "division":
                    if (b == 0)
                        return "Erreur : division par zéro !";

                    return "Résultat : " + ((double)a / b);

                default:
                    return "Opération inconnue !";
            }
        }

        public string EstPair(int nombre)
        {
            if (nombre % 2 == 0)
            {
                return "Le nombre " + nombre + " est pair.";
            }
            else
            {
                return "Le nombre " + nombre + " est impair.";
            }
        }

    }
}

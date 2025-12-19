using System;
using System.Collections.Generic;

class Voiture
{
    public string Marque;
    public int Annee;

    public Voiture(string marque, int annee)
    {
        Marque = marque;
        Annee = annee;
    }
}

class Program
{
    static void Main()
    {
        List<Voiture> voitures = new List<Voiture>()
        {
            new Voiture("Toyota", 2020),
            new Voiture("BMW", 2022),
            new Voiture("Mercedes", 2021)
        };

        int choix;

        do
        {
            Console.WriteLine("1. Afficher les voitures");
            Console.WriteLine("2. Quitter");
            Console.Write("Votre choix : ");
            choix = int.Parse(Console.ReadLine());

            switch (choix)
            {
                case 1:
                    foreach (Voiture v in voitures)
                    {
                        Console.WriteLine($"Marque : {v.Marque}, Année : {v.Annee}");
                    }
                    break;

                case 2:
                    Console.WriteLine("Au revoir !");
                    break;

                default:
                    Console.WriteLine("Choix invalide ! Veuillez saisir 1 ou 2.");
                    break;
            }

        } while (choix != 1 && choix != 2);

    }
}

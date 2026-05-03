namespace TABLEAU;

class Program
{
    static void Main(string[] args)
    {
          // 1. Demander à l'utilisateur combien d'étudiants il veut enregistrer
        Console.Write("Combien d'étudiants voulez-vous enregistrer ? ");
        int nombre = int.Parse(Console.ReadLine());

        // 2. Créer un tableau pour stocker les âges des étudiants
        int[] ages = new int[nombre];

        // 3. Saisir l'âge de chaque étudiant et le stocker dans le tableau
        for (int i = 0; i < nombre; i++)
        {
            Console.Write($"Entrez l'âge de l'étudiant {i + 1} : ");
            ages[i] = int.Parse(Console.ReadLine());
        }

        // 4. Parcourir ensuite le tableau pour afficher chaque étudiant
        Console.WriteLine("\n--- Liste des âges des étudiants (DAC) ---");
        for (int i = 0; i < ages.Length; i++)
        {
            Console.WriteLine($"Étudiant {i + 1} : {ages[i]} ans");
        }
        for (int i = 0; i < ages.Length; i++)
{
    Console.WriteLine("==================================");
    Console.WriteLine($"Étudiant numéro : {i + 1}");
    Console.WriteLine($"Âge            : {ages[i]} ans");

    // Vérification supplémentaire
    if (ages[i] < 18)
    {
        Console.WriteLine("Statut         : Mineur");
    }
    else
    {
        Console.WriteLine("Statut         : Majeur");
    }
}
Console.WriteLine("==================================");
Console.WriteLine($"Nombre total d'étudiants : {ages.Length}");

        Console.WriteLine("Appuyez sur une touche pour quitter...");
        Console.ReadKey();
    }
}

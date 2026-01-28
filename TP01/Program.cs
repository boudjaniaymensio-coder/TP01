using System.Diagnostics.Metrics;
using System.Reflection.Metadata;

int age = 25;

string nom = "Alice";

decimal taille = 1.75m;

bool estEtudiant = true;
Console.WriteLine($"{nom},{age},{taille}");
Console.WriteLine($"{estEtudiant}");

string a = "";
if (age > 10)
{
    //alors afficher... 
    a = "Vous avez entrée une valeur strictement supérieure à 10.";
}
else
{
    //sinon afficher 
    a = "Vous avez entrée une valeur inférieure ou égale à 10.";

}
Console.WriteLine(a);

for (int i = 1; i < 5; i++)
{
Console.WriteLine($"Interation {i}");
}

//Initialisation du tableau 
int[] nombres = { 10, 25, 30, 45, 50 };


// 1. Affichage avec une boucle for classique 
for (int i = 0; i < nombres.Length; i++)

{
Console.WriteLine($"Iteration {i}");
}

// Affichage avec foreach
foreach (int nombre in nombres)
{
    Console.WriteLine($"Boucle foreach : {nombre}");
}

string[] prenoms = { "Alice","Bob", "Charlie", "Diana", "Eve"};

// Affichage simple avec foreach
foreach (string prenom in prenoms)
{

}

// Affichage avec numéro (tu dois trouver la solution !)
// À compléter



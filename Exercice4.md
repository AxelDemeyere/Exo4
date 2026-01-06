### Exercice 4 Asp.NET Core
**Objectifs:** Comprendre l'utilisation de l'injection de dépendances

Recréer un projet ASP de zéro qui sera centré sur le CRUD d'une entité (exemple : un Product avec id, name, price, stocks, isOnDiscount...)

- Créer une FakeDb pour les entités (une List codée dans l'application)
- Créer un Controller et utiliser l'injection de dépendance pour afficher 2 Views et leur données:
    - la liste des entités (**/Product**)
    - une entité avec son id (**/Product/Details/{id}**)
- Une fois fini, ajouter une action **/Product/CreateRandom** pour créer une entité avec des données aléatoires  
  Elle redirigera sur la liste des entités après création (**/Product**)
- En utilisant la route précédente, ajouter un bouton pour créer un Product aléatoire en dessous de la liste
- Ajouter un bouton pour supprimer un Product depuis la liste (des ajouts seront nécessaires dans le controller)

##### Aide :
Création de string aléatoire :
```cs
public static string RandomString(string chars, int length)
{
    Random random = new Random();
    return new string(Enumerable.Repeat(chars, length)
        .Select(s => s[random.Next(s.Length)]).ToArray());
}

string chaine = RandomString("ABCDEFGHIJKLMNOPQRSTUVWXYZ", longueur);
```

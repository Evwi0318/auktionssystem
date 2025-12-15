using System;

// Klass som visar huvudmenyn för användaren
public class MainMenu
{
    // Visar menyn i en loop så användaren kan välja flera saker
    public void Show()
    {

        Console.Clear();  // Rensar skärmen
        Console.WriteLine("=== AUKTIONEN ===");
        Console.WriteLine("1. Användare");
        Console.WriteLine("2. Auktioner");
        Console.WriteLine("3. Följa Auktioner");
        Console.WriteLine("4. Bud");
        Console.WriteLine("5. Betalningar");
        Console.WriteLine("0. Avsluta");
        Console.Write("Välj ett alternativ: ");

        string choice = Console.ReadLine();  // Läser användarens val

        if (choice == "1")
        {
            //Metod för användar menyn här

        }
        else if (choice == "2")
        {
            //Metod för Auktioner menyn här


        }
        else if (choice == "3")
        {
            //Metod för Auktioner menyn här


        }
        else if (choice == "4")
        {
            //Metod för Auktioner menyn här


        }
        else if (choice == "5")
        {
            //Metod för Auktioner menyn här


        }
        else if (choice == "0")
        {
            //Metod för Avsluta menyn här

        }
        else
        {
            Console.WriteLine("Felaktigt val, tryck Enter...");
            Console.ReadLine();
        }

    }
}

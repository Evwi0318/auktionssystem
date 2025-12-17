using System;

// Meny för allt som har med budgivning att göra
public class BidMenu
{
    // Visar menyn i en loop
    public void Show()
    {
        while (true) // Gör att menyn visas igen efter varje val
        {
            Console.Clear(); // Rensar skärmen
            Console.WriteLine("=== BUD-MENY ===");
            
            // Visar inloggningsstatus under rubriken
            if (LoginCheck.CurrentUser != null)
            {
                Console.WriteLine($"Inloggad som: {LoginCheck.CurrentUser.Username}");
            }
            else
            {
                Console.WriteLine("Ej inloggad");
            }
            Console.WriteLine();
            
            Console.WriteLine("1. Lägg bud");
            Console.WriteLine("2. Visa budhistorik för auktion");
            Console.WriteLine("3. Visa högsta bud");
            Console.WriteLine("0. Tillbaka");
            Console.Write("Välj ett alternativ: ");

            // Läser användarens val, om användaren bara trycker Enter får vi en tom sträng
            string choice = Console.ReadLine() ?? string.Empty; // Läser användarens val

            if (choice == "1")
            {

            }
            else if (choice == "2")
            {

            }
            else if (choice == "3")
            {

            }
            else if (choice == "0")
            {
                return; // Går tillbaka till huvudmenyn
            }
            else
            {
                Console.WriteLine("Fel val, tryck Enter...");
                Console.ReadLine(); // Pausar
            }
        }
    }
}

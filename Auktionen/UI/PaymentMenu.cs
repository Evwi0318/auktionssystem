using System;

// Meny för allt som har med betalningar att göra
public class PaymentMenu
{
    // Visar menyn i en loop
    public void Show()
    {
        while (true) // Fortsätter visa menyn tills användaren väljer 0
        {
            Console.Clear(); // Rensar skärmen
            Console.WriteLine("=== BETALNINGS-MENY ===");
            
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
            
            Console.WriteLine("1. Skapa betalning för vinnande bud");
            Console.WriteLine("2. Visa betalning för auktion");
            Console.WriteLine("3. Markera betalning som betald");
            Console.WriteLine("0. Tillbaka");
            Console.Write("Välj ett alternativ: ");

            // Läser input, om användaren bara trycker Enter får vi en tom sträng
            string choice = Console.ReadLine() ?? string.Empty; // Läser input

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


public class UserMenu
{
    public void Show()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== ANVÄNDAR-MENY ===");
            Console.WriteLine("1. Registrera användare");
            Console.WriteLine("2. Logga in");
            Console.WriteLine("0. Tillbaka");
            Console.Write("Välj ett alternativ: ");

            string choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.WriteLine("Registrera funktion kommer senare...");
                Console.ReadLine();
            }
            else if (choice == "2")
            {
                Console.WriteLine("Login funktion kommer senare...");
                Console.ReadLine();
            }
            else if (choice == "0")
            {
                return;  // Tillbaka till huvudmenyn
            }
            else
            {
                Console.WriteLine("Felaktigt val, tryck Enter...");
                Console.ReadLine();
            }
        }
    }
}

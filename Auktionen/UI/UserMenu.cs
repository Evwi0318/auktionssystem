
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

            }
            else if (choice == "2")
            {

            }
            else if (choice == "0")
            {
                return;
            }
            else
            {
                Console.WriteLine("Felaktigt val, tryck Enter...");
                Console.ReadLine();
            }
        }
    }
}

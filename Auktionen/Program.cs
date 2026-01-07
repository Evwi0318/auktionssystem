using System;
using System.Collections.Generic;

class Program
{
    public static void Main(string[] args)
    {

        //=============================
        //DB CONNECTION TEST
        //=============================

        // Skapar en DbConnection som vet hur man kopplar upp sig mot databasen
        // DbConnection dbConnection = new DbConnection();

        // //Skapar ett Auction repository och skickar in DbConnection
        // AuctionRepository auctionRepository = new AuctionRepository(dbConnection);

        // //Anropar Getall för att hämta alla auktioner från databasen
        // List<Auction> auctions = auctionRepository.GetAll();

        // //Rubrik som förklarar vad som hämtas
        // System.Console.WriteLine("Alla auktioner i databasen:");

        // //Loopar igenom varje auktion och skriver ut id, titel och minimumbid
        // foreach (Auction auction in auctions)
        // 
        //     System.Console.WriteLine($"Id: {auction.Id}, Titel: {auction.Title}, Minsta bud: {auction.MinimumBid}kr");
        // =====================================




        //PROGRAMMET BÖRJAR HÄR
        // ============================

        // Skapar Huvud menyn här i program.cs
        // Skapar databaskoppling
        DbConnection dbConnection = new DbConnection();

        // Skapar repository för följa auktioner
        FollowAuctionRepository followAuctionRepository =
            new FollowAuctionRepository(dbConnection);

        AuctionRepository auctionRepository = new AuctionRepository(dbConnection);

        // Skapar service för följa auktioner
        FollowAuctionService followAuctionService =
            new FollowAuctionService(followAuctionRepository);


        AuctionService auctionService =
            new AuctionService(auctionRepository);

        // Skapar repository för användare
        UserRepository userRepository = new UserRepository(dbConnection);

        // Skapar UserService
        UserService userService = new UserService(userRepository);

        // Skapar repository för notiser
        NotificationRepository notificationRepository = new NotificationRepository(dbConnection);

        // Skapar NotificationService och skickar in NotificationRepository och UserService
        NotificationService notificationService = new NotificationService(notificationRepository, userService);

        // Skapar huvudmenyn och skickar in servicen
        MainMenu menu = new MainMenu(followAuctionService, auctionService, notificationService);

        // Startar huvudmenyn
        menu.Show();




    }



}
using System;
using System.Collections.Generic;

class Program
{
    public static void Main(string[] args)
    {

        DbConnection dbConnection = new DbConnection();

        FollowAuctionRepository followAuctionRepository =
            new FollowAuctionRepository(dbConnection);

        AuctionRepository auctionRepository = new AuctionRepository(dbConnection);

        FollowAuctionService followAuctionService =
            new FollowAuctionService(followAuctionRepository);


        AuctionService auctionService =
            new AuctionService(auctionRepository);

        UserRepository userRepository = new UserRepository(dbConnection);

        UserService userService = new UserService(userRepository);

        NotificationRepository notificationRepository = new NotificationRepository(dbConnection);

        NotificationService notificationService = new NotificationService(notificationRepository, userService);

        MainMenu menu = new MainMenu(followAuctionService, auctionService, notificationService);

        menu.Show();




    }



}
using Assignment2.Classes;
using Assignment2.Interfaces;
using System;
using System.Data;
using System.Net;
using System.Threading.Channels;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Assignment2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //Define an interface named IShape with a property Area and a method DisplayShapeInfo.
            //Create two interfaces, ICircle and IRectangle, that inherit from IShape.
            //Implement these interfaces in classes Circle and Rectangle. 
            //Test your implementation by creating instances of both classes and displaying their shape information.

            Circle C01 = new Circle();
            C01.DisplayShapeInfo();
            C01.Area = 10;
            Console.WriteLine($"This Is Class Circle And Shape Area is {C01.Area}");

            Rectangle R01 = new Rectangle();
            R01.DisplayShapeInfo();
            R01.Area = 26;
            Console.WriteLine($"This Is Class Rectangle And Shape Area is {R01.Area}");


            #endregion

            #region Q2
            //    In this example,
            //    
            //   1 - We start by defining the IAuthenticationService interface with two methods: AuthenticateUser and AuthorizeUser.
            //   The BasicAuthenticationService class implements this interface and provides the specific implementation for these methods.

            //   2-In the BasicAuthenticationService class, 
            //   the AuthenticateUser method compares the provided username and password with the stored credentials.It returns true if the user is authenticated and false otherwise.
            //   The AuthorizeUser method checks if the user with the given username has the specified role.It returns true if the user is authorized and false otherwise.

            //   3-In the Main method, we create an instance of the BasicAuthenticationService class and assign it to the authService variable of type IAuthenticationService.
            //    We then call the AuthenticateUser and AuthorizeUser methods using this interface reference.

            //   This implementation allows you to switch the authentication service implementation easily by 
            //   creating a new class that implements the IAuthenticationService interface 
            //   and providing the desired logic for authentication and authorization.




            //BasicAuthenticationService authService = new BasicAuthenticationService("Youssef" , "Youssef@123" , true);

            //authService.AuthorizeUser();
            //authService.AuthenticateUser();


            //BasicAuthenticationService authService2 = new BasicAuthenticationService();
            //authService2 = authService;

            //authService2.AuthenticateUser();
            //authService2.AuthorizeUser();








            #endregion

            #region Q3
           // 1 - we define the INotificationService interface with a method SendNotification that takes a recipient and a message as parameters.
           //2-We then create three classes: EmailNotificationService, SmsNotificationService, and PushNotificationService, which implement the INotificationService interface.
           //3-In each implementation, we provide the logic to send notifications through the respective communication channel:
           //4-The EmailNotificationService class simulates sending an email by outputting a message to the console.
           //5-The SmsNotificationService class simulates sending an SMS by outputting a message to the console.
           //6-The PushNotificationService class simulates sending a push notification by outputting a message to the console.
           //7-In the Main method, we create instances of each notification service class and call the SendNotification method with sample recipient and message values.
           //This implementation allows you to easily switch between different notification channels by creating new classes that implement the INotificationService interface and provide the specific logic for each channel.

            //INotificationService Em01 = new EmailNotificationService();
            //INotificationService P01 = new PushNotificationService();
            //INotificationService SMS01 = new SmsNotificationService();

            //Em01.SendNotification("yosefmohmed533255@gmail.com", "Welcome Email");
            //P01.SendNotification("Notificatin Success", "Welcome Notification");
            //SMS01.SendNotification("01124594540", "Welcome SMS Notification");


            #endregion

        }
}
}

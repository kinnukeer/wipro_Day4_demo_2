using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace Day4_demo_2
{
    public static class PlatformConfig
    {
        // Global platform name
        public static string PlatformName = "EduLearn";

        // Total registered users (shared across all sessions)
        public static int TotalRegisteredUsers = 0;

        // Maximum login attempts allowed globally
        public static int MaxLoginAttempts = 3;

        // Global discount rate for courses
        //public static double GlobalDiscountRate = 0.10; // 10%
    }
    public class User
    {
        public string UserName { get; set; }
        public string Email { get; set; }

        // Constructor
        public User(string name, string email)
        {
            UserName = name;
            Email = email;

            // Every time a user is created, increment global count
            PlatformConfig.TotalRegisteredUsers++;
        }

        public void DisplayUserDetails()
        {
            Console.WriteLine($"User: {UserName}, Email: {Email}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Display platform name (static property)
            Console.WriteLine($"Platform: {PlatformConfig.PlatformName}");
            Console.WriteLine($"Max Login Attempts: {PlatformConfig.MaxLoginAttempts}");
            //Console.WriteLine($"Global Discount Rate: {PlatformConfig.GlobalDiscountRate * 100}%");

            // Create user objects (instance-based)
            User u1 = new User("keer", "keer@example.com");
            User u2 = new User("nani", "nani@example.com");

            // Display user details
            u1.DisplayUserDetails();
            u2.DisplayUserDetails();

            // Show total registered users (static property)
            Console.WriteLine($"Total Registered Users: {PlatformConfig.TotalRegisteredUsers}");
        }
    }



}

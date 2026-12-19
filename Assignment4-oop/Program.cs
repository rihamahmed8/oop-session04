using System.Diagnostics.Contracts;

namespace Assignment4_oop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01 — Theoretical Questions
            #region Q1 Abstraction
            //a) What is Abstraction in Object - Oriented Programming ?
            /* is a process of hiding the implementation details and showing only the essential features of an object 
             to the user */
            //b) Why is abstraction considered one of the four pillars of OOP ?
            //Because it reduces complexity, hides implementation details, and makes the code easier to understand, maintain, and extend.
            #endregion
            #region Q2 Abstract Classes vs. Interfaces
            //a) What is the difference between an Abstract Class and an Interface ?
            /*Abstract Class: Can contain abstract and implemented methods.,
            Can contain fields and constructors.,A class can inherit from only one class.,
            Can have different access modifiers.*/
            /*Interface:Defines a contract that implementing classes must follow.,
            Cannot contain instance fields or constructors., A class can implement multiple interfaces.,
            Interface members are public by default.*/
            //b) When would you choose an Interface instead of an Abstract Class ?
            //I choose an Interface when I want different classes to share the same behavior contract without forcing them to inherit from the same base class.
            //c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?
            //A class can inherit from only one abstract class, but it can implement multiple interfaces.
            #endregion
            #endregion
            #region Part 02 — Practical
            // a. Create one StandardShipment.
            StandardShipment standard = new StandardShipment(
                "SH001", "Laptop", 10, 45, null);
            //b.Create one ExpressShipment.
           ExpressShipment express = new ExpressShipment(
                "SH002", "Mobile", 10, 20, null, 30);
            //c.Create one InternationalShipment.
            InternationalShipment international = new InternationalShipment(
                "SH003", "Camera", 10, 160, null, "Germany", 50);

            // d. Add all shipments to the DeliveryCenter.
            DeliveryCenter center = new DeliveryCenter();

            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            Console.WriteLine("==========================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("==========================================");

            // e. Print all shipment details
            center.PrintAllShipments();

            Console.WriteLine("==========================================");
            Console.WriteLine("Tracking Status");
            Console.WriteLine("==========================================");

            // f. Print the tracking status of every shipment.
            center.PrintTrackingStatuses();

            Console.WriteLine("==========================================");
            Console.WriteLine("Insurance");
            Console.WriteLine("==========================================");

            // g.  Print the insurance cost of every shipment.
            DeliveryReport report = new DeliveryReport();

            Console.WriteLine("Standard Shipment Insurance:");
            report.PrintInsurance(standard);

            Console.WriteLine("Express Shipment Insurance:");
            report.PrintInsurance(express);

            Console.WriteLine("International Shipment Insurance:");
            report.PrintInsurance(international);

            Console.WriteLine("==========================================");

            // h.  Store the shipment objects in an ITrackable[] array and print their tracking statuses.
            ITrackable[] trackableShipments =
            {
                standard,
                express,
                international
            };

            Console.WriteLine("Tracking Using ITrackable Array:");

            foreach (ITrackable shipment in trackableShipments)
            {
                Console.WriteLine(shipment.GetTrackingStatus());
            }

            // i. Store the shipment objects in an IInsurable[] array and print their insurance values.
            IInsurable[] insurableShipments =
            {
                standard,
                express,
                international
            };

            Console.WriteLine("Insurance");

            foreach (IInsurable shipment in insurableShipments)
            {
                Console.WriteLine(
                    $"{shipment.CalculateInsurance():F2} EGP");
            }

            Console.WriteLine("==========================================");
            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");
            #endregion
        }
    }
}

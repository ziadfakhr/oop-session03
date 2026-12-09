
using SmartDeliveryManagementSystem.Models;
using SmartDeliveryManagementSystem.Services;
using System.Numerics;
using static System.Net.Mime.MediaTypeNames;

namespace SmartDeliveryManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //theoretical -------------------->
            #region Assignment 03 - Theory
            // Q1 a) Overloading vs Overriding
            // -----> Overloading: same name, different parameters, same class, resolved at compile time.
            // -----> Overriding: same name and same parameters in a child class, resolved at runtime.
            // Q1 b) Static vs Dynamic binding
            // -----> Static: the compiler decides which method to call (overloads, non-virtual methods).
            // -----> Dynamic: the runtime decides from the object's real type (virtual + override).




            // Q2 a) sealed class -----> cannot be inherited.
            // Q2 b) sealed class vs sealed method -----> class stops inheritance, method stops overriding.
            // Q2 c) can a sealed method be overridden? -----> No, sealed ends the override chain.
            #endregion

            //######################################

            // practical ----------->


            
            Driver driver = new Driver("D001", "Ahmed Mohamed", "01001234567");

            
            DeliveryCenter center = new DeliveryCenter("Delivery Center");

            
            center.Driver = driver;

            
            DeliveryAddress standardAddress = new DeliveryAddress("Cairo", "Tahrir Street", 15);

            StandardShipment standard = new StandardShipment("SH001", "Laptop", 3, 80, standardAddress);

            
            DeliveryAddress expressAddress = new DeliveryAddress("Giza", "Pyramids Street", 22);

            ExpressShipment express = new ExpressShipment(
                "SH002", "Mobile Phone", 2, 60, expressAddress, 30);

            
            DeliveryAddress internationalAddress = new DeliveryAddress("Alexandria", "Corniche Street", 8);

            InternationalShipment international = new InternationalShipment("SH003", "Television", 8, 120, internationalAddress, "Germany", 100);

            
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            
            center.PrintAllShipments();

            
            Console.WriteLine("==========================================");
            Console.WriteLine();
            Console.WriteLine("Printing Using DeliveryHelper...");
            Console.WriteLine();

            DeliveryHelper.PrintShipmentDetails(standard);
            DeliveryHelper.PrintShipmentDetails(express);
            DeliveryHelper.PrintShipmentDetails(international);

            Console.WriteLine("==========================================");
            Console.WriteLine();

            
            Console.WriteLine("Updating Weight...");
            Console.WriteLine();
            Console.WriteLine($"Original Weight : {standard.Weight} KG");

            standard.UpdateWeight(5);
            Console.WriteLine($"Updated Weight : {standard.Weight} KG");

            standard.UpdateWeight(5, 0.5m);
            Console.WriteLine($"Updated Weight After Packing : {standard.Weight} KG");

            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine();

            
            Shipment[] mixedShipments = new Shipment[3];
            mixedShipments[0] = standard;
            mixedShipments[1] = express;
            mixedShipments[2] = international;

            Console.WriteLine("Printing Using Shipment[]...");
            Console.WriteLine();

            foreach (Shipment shipment in mixedShipments)
            {
                Console.WriteLine($"{DeliveryHelper.GetTypeName(shipment)}...");


                Console.WriteLine();
            }

            Console.WriteLine("==========================================");
            Console.WriteLine();

            
            Console.WriteLine("Sealed Class & Sealed Method...");
            Console.WriteLine();

            CompletedShipment completed = new CompletedShipment(
                "SH004", "Documents", 1, 40,
                new DeliveryAddress("Cairo", "Nasr City", 5),
                new DateTime(2026, 12, 9));

            completed.PrintShipment();
            Console.WriteLine();

            PriorityInternationalShipment priority = new PriorityInternationalShipment(
                "SH005", "Medical Supplies", 4, 150,
                new DeliveryAddress("Cairo", "Heliopolis", 12),
                "France", 200, "High");

            Console.WriteLine(priority.GenerateCustomsReport());
            Console.WriteLine();



            Console.WriteLine("==========================================");

            
            
        }

        //  from Assignment 02: string indexer, RemoveShipment, struct copy test.
        private static void DemoAssignment02Features(DeliveryCenter center)
        {
            Console.WriteLine();
            Console.WriteLine("--- Assignment 02 Features ---");

            Shipment? found = center["SH002"];

            if (found != null)
                found.PrintShipment();
            else
                Console.WriteLine("Shipment not found.");

            if (center.RemoveShipment("SH003"))
                Console.WriteLine("Shipment Removed Successfully.");
            else
                Console.WriteLine("Shipment not found.");

            center.PrintAllShipments();

            Console.WriteLine("--- Struct Copy Test ---");

            DeliveryAddress original = new DeliveryAddress("Cairo", "Tahrir Street", 15);
            DeliveryAddress copy = original;

            copy.Street = " Street";
            copy.BuildingNumber = 20;

            Console.WriteLine("Original: " + original.GetFullAddress());
            Console.WriteLine("Copy: " + copy.GetFullAddress());

        }
    }
}




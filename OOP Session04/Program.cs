using OOP_Session04.interfaces;
using OOP_Session04.shipments;

namespace OOP_Session04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region part 1
            #region Q1
            //a) value type : actual value will copid |||| reference type : will copy the address of the value
            //b) no its copy reference of the abject so we have to names carry same address of object
            //c) copy object you copy values inside object while copy reference you copy address of object
            #endregion
            #region Q2
            //a) shallow copy : ceriate nwe obj and copy value type fields only while reference type fields will copy address only

            //b) deep copy : create new obj and copy value type fields and reference type fields as well 

            //c) they will point to same object in memory so if you change value of one object it will affect the other object as well

            //d) they will ceriate new object and copy values inside refrence type fields as well so if you change value of one object it will not affect the other object as well

            // e) when an object contains reference type fields such as arrays or other objects that need to be modified independently without affecting the original object
            #endregion
            #region Q3
            //a)static members are shared among all instances of a class, while instance members are unique to each instance of a class
            //b) static methods can be called without creating an instance of the class we use it wjen we need to make method shared all over instances and it can't access instance members of the class
            //c) static constructor initializes static members of a class It executes automatically once before the class is first used
            //d) static class is a class that can only contain static members and cannot be instantiated 
            #endregion
            #region Q4
            //a) extention method : it allow you to add new methods to existing types without modifying the original type or creating a new derived type
            //b) this 
            //c) static class
            //d) static 
            //e) no
            #endregion
            #region Q5
            //a) allow you to split class definationinto multiple files
            //b) to organize large classes
            //c) method declaration and implementation can be in different files
            //d)nothing happen compiler remove decleration and all calls of it in compilation time
            #endregion
            #endregion
            #region part2 
            
                DeliveryUtilities.PrintSystemTitle();

                Console.WriteLine("Creating Shipments...");
                DeliveryUtilities.PrintSeparator();

                var address1 = new DeliveryAddress ("Cairo","noza",123);
                var address2 = new DeliveryAddress("Giza","helioplis",456);
                var address3 = new DeliveryAddress("Alexandria","qala",789);

                Shipment shipment1 = new StandardShipment(
                    "SH001", "Standard delivery", 3, 100m, address1);

                Shipment shipment2 = new ExpressShipment(
                    "SH002", "Express delivery", 2, 150m, address2, 50m);

                Shipment shipment3 = new InternationalShipment(
                    "SH003", "International delivery", 8, 300m,
                    address3, "UAE", 100m);

                Console.WriteLine("Standard Shipment Created");
                Console.WriteLine("Express Shipment Created");
                Console.WriteLine("International Shipment Created");

                Console.WriteLine(
                    $"\nTotal Shipments Created : " +
                    $"{Shipment.GetTotalShipmentsCreated()}");

                DeliveryUtilities.PrintSeparator();
                Console.WriteLine("Object Copying");
                DeliveryUtilities.PrintSeparator();

                Shipment assignedShipment = shipment1;

                Console.WriteLine(
                    $"Original Shipment  : {shipment1.TrackingCode}");

                Console.WriteLine(
                    $"Assigned Shipment  : {assignedShipment.TrackingCode}");

                Console.WriteLine(
                    $"Same Object : {ReferenceEquals(shipment1, assignedShipment)}");

                DeliveryUtilities.PrintSeparator();
                Console.WriteLine("Shallow Copy");
                DeliveryUtilities.PrintSeparator();

                Shipment shallowCopy = shipment1.ShallowCopy();

                Console.WriteLine(
                    $"Original Shipment Address : {shipment1.Destination.City}");

                Console.WriteLine(
                    $"Copied Shipment Address   : {shallowCopy.Destination.City}");

                Console.WriteLine("\nChanging copied shipment address...");

                shallowCopy.Destination.City = "Giza";

                Console.WriteLine(
                    $"Original Shipment Address : {shipment1.Destination.City}");

                Console.WriteLine(
                    $"Copied Shipment Address   : {shallowCopy.Destination.City}");

                Console.WriteLine(
                    $"Same DeliveryAddress Object : " +
                    $"{ReferenceEquals(shipment1.Destination, shallowCopy.Destination)}");

                shipment1.Destination.City = "Cairo";

                DeliveryUtilities.PrintSeparator();
                Console.WriteLine("Deep Copy");
                DeliveryUtilities.PrintSeparator();

                Shipment deepCopy = shipment1.DeepCopy();

                Console.WriteLine(
                    $"Original Shipment Address : {shipment1.Destination.City}");

                Console.WriteLine(
                    $"Copied Shipment Address   : {deepCopy.Destination.City}");

                Console.WriteLine("\nChanging copied shipment address...");

                deepCopy.Destination.City = "Giza";

                Console.WriteLine(
                    $"Original Shipment Address : {shipment1.Destination.City}");

                Console.WriteLine(
                    $"Copied Shipment Address   : {deepCopy.Destination.City}");

                Console.WriteLine(
                    $"Same DeliveryAddress Object : " +
                    $"{ReferenceEquals(shipment1.Destination, deepCopy.Destination)}");

                DeliveryUtilities.PrintSeparator();
                Console.WriteLine("Extension Methods");
                DeliveryUtilities.PrintSeparator();

                Console.WriteLine(shipment1.GetSummary());
                Console.WriteLine(shipment2.GetSummary());
                Console.WriteLine(shipment3.GetSummary());

                Console.WriteLine();

                Console.WriteLine(
                    $"{shipment1.TrackingCode} Is Delivered : " +
                    $"{shipment1.IsDelivered()}");

                Console.WriteLine(
                    $"{shipment3.TrackingCode} Is Delivered : " +
                    $"{shipment3.IsDelivered()}");

          

                DeliveryUtilities.PrintSeparator();
                Console.WriteLine("Static Utilities");
                DeliveryUtilities.PrintSeparator();

                DeliveryUtilities.PrintSystemTitle();

                Console.WriteLine(
                    $"Total Shipments Created : " +
                    $"{Shipment.GetTotalShipmentsCreated()}");


              

                DeliveryUtilities.PrintSeparator();
                Console.WriteLine("Assignment Completed!");
                DeliveryUtilities.PrintSeparator();
            
            #endregion

        }
    }
}

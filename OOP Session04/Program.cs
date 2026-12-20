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
            //a) it is hiding impelmentation details and show only essintial features 
            //b) brcause it reduse complexity and improve mentinance and improve security and promotes flexibility and reuse
            #endregion
            #region Q2
            //a) abstract : can have field    | can use any access modifier | inherit one class
            //   interface: can't have fieald | members public only         | implement any interface 

            //b) abstract : when classes have common proberty and functions |classes have relation 
            //   interface: when classes ar not related woith inheritance | when you want class to implement multuible contracts | diffrent classes want to implement same function 

            //c) abstract : class inherit from one abstract class only 
            //   interface: class can implement many interfaces
            #endregion
            #endregion

            #region part 2
            // a.b.c
            DeliveryAddress destination = new DeliveryAddress("city", "street", 123);
            StandardShipment s1 = new StandardShipment("SH001", "Laptop", 2, 15m, destination);

            ExpressShipment s2 = new ExpressShipment("SH002", "Phone", 1, 25m, destination, 30m);

            InternationalShipment s3 = new InternationalShipment("SH003", "Computer", 5, 40m, destination,"Germany", 100m);

            DeliveryCenter center = new DeliveryCenter();

            //d
            center.AddShipment(s1);
            center.AddShipment(s2);
            center.AddShipment(s3);

            //e
          
            center.PrintAllShipments();

            //f
            Console.WriteLine("==========================================");
            Console.WriteLine("Tracking Status");
            center.PrintTrackingStatuses();

            //g

            Console.WriteLine("==========================================");
            Console.WriteLine("Insurance");

            center.PrintInsurance();
            Console.WriteLine("==========================================");


            //h
            Console.WriteLine("tracing status again from main");

            ITrackable[] trackableShipments =
            {
                s1,
                s2,
                s3
            };

            foreach (ITrackable item in trackableShipments)
            {
                Console.WriteLine(item.GetTrackingStatus());
            }

            //i
            Console.WriteLine("==========================================");
            Console.WriteLine("Insurance again from main");

            IInsurable[] insurableShipments =
            {
                s1,
                s2,
                s3
            };

            foreach (IInsurable item in insurableShipments)
            {
                Console.WriteLine(item.CalculateInsurance());
            }
            #endregion
        }
    }
}

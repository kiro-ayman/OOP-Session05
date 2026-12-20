using OOP_Session04.interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session04.shipments
{
    internal class StandardShipment : Shipment, ITrackable,IInsurable
    {

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (decimal)Weight * 5; }
        }
        public StandardShipment(string trackingCode, string discription, double weight, decimal deliveryFee, DeliveryAddress destination) : base(trackingCode, discription, weight, deliveryFee, destination)
        {
        }


        public override void PrintShipment()
        {
            Console.WriteLine("----------------------------");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Discription}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");

            Console.WriteLine($"estimated cost: {EstimatedCost}");

            Console.WriteLine("----------------------------");

        }

        public string GetTrackingStatus()
        {
            return $"Shipment  {TrackingCode} is ready.";
        }

        public decimal CalculateInsurance()
        {
            return 0.5m * EstimatedCost;
        }
    }
}

using OOP_Session04.interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session04.shipments
{
    internal class ExpressShipment : Shipment ,ITrackable, IInsurable
    {
        decimal extraFee;
        public decimal ExtraFee
        {
            get { return extraFee; }
            set { if (value >= 0) extraFee = value; }
        }
        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (decimal)Weight * 10 + ExtraFee; }
        }
        public ExpressShipment(string trackingCode, string discription, double weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee) : base(trackingCode, discription, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;

        }
        public override void PrintShipment()
        {
            Console.WriteLine("----------------------------");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Discription}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
            Console.WriteLine($"Extra Fee: {ExtraFee}");

            Console.WriteLine("----------------------------");

        }

        public string GetTrackingStatus()
        {
            return $"Shipment  {TrackingCode} is been delivered.";
        }

        public  decimal CalculateInsurance()
        {
            return 0.8m * EstimatedCost;
        }
    }
}

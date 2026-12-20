using OOP_Session04.interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session04.shipments
{

    internal class InternationalShipment : Shipment, ITrackable,IInsurable
    {
        string destinationCountry;
        decimal customsFee;

        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                    destinationCountry = value;
            }
        }

        public decimal CustomsFee
        {
            get { return customsFee; }
            set { if (value >= 0) customsFee = value; }
        }

        public override decimal EstimatedCost 
        {
            get { return DeliveryFee + (decimal)Weight * 10 + CustomsFee; }
        }
        public InternationalShipment(string trackingCode, string discription, double weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee) : base(trackingCode, discription, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("----------------------------");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Discription}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");


            Console.WriteLine($"estimated cost: {EstimatedCost}"); Console.WriteLine($"Estimated Cost: {EstimatedCost}");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee}");

            Console.WriteLine("----------------------------");

        }

        public string GetTrackingStatus()
        {
            return $"Shipment  {TrackingCode} is out of delivery.";
        }

        public decimal CalculateInsurance()
        {
            return 0.12m * EstimatedCost;
        }
    }
}

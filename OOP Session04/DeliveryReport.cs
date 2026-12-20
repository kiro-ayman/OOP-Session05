using OOP_Session04.interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session04
{
    internal class DeliveryReport
    {
        public void PrintShipment(ITrackable shipment) 
        {
            Console.WriteLine($"Tracking Status: {shipment.GetTrackingStatus()}");
        }

        public void PrintInsurance(IInsurable shipment)
        {
            Console.WriteLine($"Insurance Cost: {shipment.CalculateInsurance()}");
        }
    }
}

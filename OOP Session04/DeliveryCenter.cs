using OOP_Session04.interfaces;
using OOP_Session04.shipments;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session04
{
    internal class DeliveryCenter

    {


        private Shipment[] shipments = new Shipment[20];

        string currentName;


        public string CurrentName
        {
            get { return currentName; }
            set { if (!string.IsNullOrEmpty(value)) currentName = value; }
        }
        public Driver Driver { get; set; }



        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length)
                    return shipments[index];

                return null;

            }
            set
            {
                if (index >= 0 && index < shipments.Length)
                    shipments[index] = value;
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                foreach (Shipment shipment in shipments)
                {
                    if (trackingCode == shipment.TrackingCode)
                    {
                        return shipment;
                    }

                }
                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                {
                    shipments[i] = null;
                    return true;
                }
            }
            return false;
        }


        public void PrintAllShipments()
        {
            Console.WriteLine($"Delivery Center: {CurrentName}");
            Console.WriteLine("================================");
            foreach (Shipment shipment in shipments)
            {
                if (shipment != null)
                {
                    shipment.PrintShipment();
                }
            }
        }

        public void PrintTrackingStatuses() 
        {
            foreach (ITrackable item in shipments)
            {
                if (item != null )
                {
                    Console.WriteLine(item.GetTrackingStatus());
                }
            }

        }

        public void PrintInsurance()
        {
            foreach (IInsurable item in shipments)
            {
                if (item != null)
                {
                    Console.WriteLine(item.CalculateInsurance());
                }
            }

        }
    }
}

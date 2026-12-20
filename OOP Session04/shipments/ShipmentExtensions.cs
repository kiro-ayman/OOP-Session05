using OOP_Session04.interfaces;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;

namespace OOP_Session04.shipments
{
    internal static class ShipmentExtensions
    {
       public static string GetSummary(this Shipment shipment)
        {
            string shipmentStatus="unkown";
            if(shipment is ITrackable trackableShipment)
            {
                shipmentStatus = trackableShipment.GetTrackingStatus();
            }
            return $"|{shipment.TrackingCode}|{shipment.GetType().Name}|{shipment.Weight}|{shipmentStatus}";
        }

        public static bool IsDelivered(this Shipment shipment)
        {
            if(shipment is ITrackable trackableShipment)
            {
                return trackableShipment.GetTrackingStatus() == $"Shipment {shipment.TrackingCode} is been delivered.";
            }
            return false;
        }
    }
}

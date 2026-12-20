using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session04.shipments
{
    internal abstract class Shipment
    {
        #region fields
        string _trackingCode;
        string _discription;
        double _weight;
        decimal _deliveryFee;
        DeliveryAddress _destination;
        #endregion


        #region proberty
        public string TrackingCode
        {
            get { return _trackingCode; }
        }

        public string Discription
        {
            get { return _discription; }
            set { if (!string.IsNullOrEmpty(value)) _discription = value; }
        }

        public double Weight
        {
            get { return _weight; }
            set { if (value > 0) _weight = value; }
        }

        public decimal DeliveryFee
        {
            get { return _deliveryFee; }
            private set { if (value >= 0) _deliveryFee = value; }
        }

        public DeliveryAddress Destination
        {

            get { return new DeliveryAddress(_destination.City, _destination.Street, _destination.BuildingNumber); }

        }

        public abstract decimal EstimatedCost { get; }


        #endregion


        #region constructor

        public Shipment(string trackingCode)
        {
            _trackingCode = trackingCode;
            _discription = "Unknown";
            _weight = 1;
            _deliveryFee = 50;
        }

        public Shipment(string trackingCode, string discription, double weight, decimal deliveryFee, DeliveryAddress destination)
        {
            if (string.IsNullOrEmpty(trackingCode))
                throw new ArgumentException("Tracking code cannot be null or empty");

            if (string.IsNullOrEmpty(discription))
                throw new ArgumentException("Description cannot be null or empty");

            if (weight <= 0)
                throw new ArgumentException("Weight must be greater than zero");

            if (deliveryFee < 0)
                throw new ArgumentException("Delivery fee cannot be negative");


            this._destination = new DeliveryAddress(destination.City, destination.Street, destination.BuildingNumber);
            _trackingCode = trackingCode;
            Discription = discription;
            Weight = weight;
            DeliveryFee = deliveryFee;

        }
        #endregion

        #region methods

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        public void UpdateWeight(double newWeight)
        {
            if (newWeight > 0)
                Weight = newWeight;
        }
        public void UpdateWeight(double newWeight, double extraWeight)
        {
            if (newWeight > 0 && extraWeight > 0)
                Weight = newWeight + extraWeight;
        }
        public abstract void PrintShipment();
        #endregion
    }
}

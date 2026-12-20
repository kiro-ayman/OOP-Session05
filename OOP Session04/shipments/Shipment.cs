using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session04.shipments
{
    internal  class Shipment
    {
        #region fields
        string _trackingCode;
        string _discription;
        double _weight;
        decimal _deliveryFee;
        DeliveryAddress _destination;
        static int TotalShipmentsCreated = 0;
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
            get { return _destination; }

            set
            {
                if (value != null)
                    _destination = value;
            }
        }

        public virtual decimal EstimatedCost { get; }



        #endregion


        #region constructor
         static Shipment()
        {
            TotalShipmentsCreated = 0;

            Console.WriteLine("Shipment System Initialized");
        }

        public Shipment(string trackingCode)
        {
            _trackingCode = trackingCode;
            _discription = "Unknown";
            _weight = 1;
            _deliveryFee = 50;
            TotalShipmentsCreated++;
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
            TotalShipmentsCreated++;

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
        public virtual void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {this.TrackingCode}");
            Console.WriteLine($"Description: {this.Discription}");
            Console.WriteLine($"Weight: {this.Weight}");
            Console.WriteLine($"Delivery Fee: {this.DeliveryFee}");
            Console.WriteLine($"Destination: {this.Destination}");
        }

        public Shipment Copyshipment()
        {
            return new Shipment(this.TrackingCode, this.Discription, this.Weight, this.DeliveryFee, this.Destination);
        }

        public Shipment ShallowCopy()
        {
            return (Shipment)this.MemberwiseClone();
        }

        public Shipment DeepCopy()
        {
            DeliveryAddress newDeliveryAddress = new DeliveryAddress(this.Destination.City, this.Destination.Street, this.Destination.BuildingNumber);
            return new Shipment(this.TrackingCode, this.Discription, this.Weight, this.DeliveryFee, newDeliveryAddress);
        }

        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }
        #endregion
    }
}

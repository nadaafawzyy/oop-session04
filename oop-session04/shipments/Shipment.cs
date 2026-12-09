using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session04
{
    public abstract class Shipment
    {
        private string _trackingCode = "SH-101";
        public string TrackingCode => _trackingCode;

        private string _description = "Unknown";
        public string Description
        {
            get => _description;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _description = value;
            }
        }
        public decimal Weight
        {
            get => field;
            set
            {
                if (value > 0)
                    field = value;
            }
        }
        private decimal _deliveryFee = 50;
        public decimal DeliveryFee
        {
            get => _deliveryFee;
            private set
            {
                if (value > 0)
                {
                    _deliveryFee = value;
                }
            }
        }
        public DeliveryAddress Destination { get; set; }
        public Shipment(string trackingCode)
        {
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            Destination = new DeliveryAddress("Unknown", "Unknown", 0);

            if (!string.IsNullOrWhiteSpace(trackingCode))
                _trackingCode = trackingCode;
        }
        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            if (!string.IsNullOrWhiteSpace(trackingCode))
                _trackingCode = trackingCode;

            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }


        public void UpdateWeight(decimal newWeight)
        {
            if (newWeight > 0)
                Weight = newWeight;
        }

        public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
        {
            if (newWeight > 0 && extraPackingWeight >= 0)
                Weight = newWeight + extraPackingWeight;
        }
        public abstract decimal EstimatedCost { get; }
        public abstract void PrintShipment();


    }

}

//assignment 4


//public virtual decimal EstimatedCost => DeliveryFee + (Weight * 5);
//public virtual void PrintShipment()
//{
//    Console.WriteLine($"Tracking Code: {_trackingCode}");
//    Console.WriteLine($"Description: {Description}");
//    Console.WriteLine($"Weight: {Weight} KG");
//    Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
//    Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
//    Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
//}

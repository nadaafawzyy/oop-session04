using oop_session04;
using System;

namespace oop_session04.shipments
{
    public class ExpressShipment : Shipment, ITrackable, IInsurable
    {
        private decimal _extraFee = 0;

        public decimal ExtraFee
        {
            get => _extraFee;
            set
            {
                if (value >= 0)
                    _extraFee = value;
            }
        }

        public ExpressShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            decimal extraFee) : base(trackingCode, description, weight, deliveryFee, destination)
        { ExtraFee = extraFee;
        
        }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + ExtraFee;
        public override void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
            Console.WriteLine($"Extra Fee: {ExtraFee} EGP");
        }
        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.08m;
        }
        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Out for Delivery.";
        }
    }
}

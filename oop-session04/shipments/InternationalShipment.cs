using oop_session04;
using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session04.shipments
{
    public class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        private string _destinationCountry = "Unknown";
        public string? DestinationCountry
        {
            get => _destinationCountry;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _destinationCountry = value;
            }
        }
        private decimal _customsFee = 0;
        public decimal CustomsFee
        {
            get => _customsFee;
            set
            {
                if (value >= 0)
                    _customsFee = value;
            }
        }
        public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + CustomsFee;

        public InternationalShipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination, string destinationCountry, decimal customsFee)
            : base(TrackingCode, Description, Weight, DeliveryFee, Destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }
        public override void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee} EGP");
        }
        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs Report for {TrackingCode} - Country: {DestinationCountry}, Customs Fee: {CustomsFee} EGP");
        }
        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }
        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} has been Delivered.";
        }
    }

}

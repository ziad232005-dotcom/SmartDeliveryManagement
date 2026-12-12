using System;

namespace SmartDeliveryManagement
{
    // InternationalShipment is another child class of Shipment.
    public class InternationalShipment : Shipment
    {
        private string _destinationCountry;
        private decimal _customsFee;

        // DestinationCountry cannot be null, empty, or whitespace.
        // Invalid values are ignored.
        public string DestinationCountry
        {
            get { return _destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _destinationCountry = value;
                }
            }
        }

        // CustomsFee must be zero or greater.
        // Invalid values are ignored.
        public decimal CustomsFee
        {
            get { return _customsFee; }
            set
            {
                if (value >= 0)
                {
                    _customsFee = value;
                }
            }
        }

        // Override adds CustomsFee to the normal shipment cost.
        // Formula: DeliveryFee + (Weight * 5) + CustomsFee
        public override decimal EstimatedCost
        {
            get { return base.EstimatedCost + CustomsFee; }
        }

        // Constructor chaining initializes the common fields in Shipment.
        public InternationalShipment(string trackingCode, string description, decimal weight,
            decimal deliveryFee, DeliveryAddress destination,
            string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            _destinationCountry = "Unknown";
            _customsFee = 0;

            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        // Print common information, then the international-only information.
        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine("Destination Country: " + DestinationCountry);
            Console.WriteLine("Customs Fee: " + CustomsFee + " EGP");
        }
    }
}

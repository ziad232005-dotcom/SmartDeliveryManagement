using System;

namespace SmartDeliveryManagement
{
    // ExpressShipment is a child class of Shipment.
    public class ExpressShipment : Shipment
    {
        private decimal _extraFee;

        // ExtraFee must be zero or greater.
        // If a negative number is entered, the previous value stays unchanged.
        public decimal ExtraFee
        {
            get { return _extraFee; }
            set
            {
                if (value >= 0)
                {
                    _extraFee = value;
                }
            }
        }

        // Override changes the parent's EstimatedCost formula.
        // New formula: DeliveryFee + (Weight * 5) + ExtraFee
        public override decimal EstimatedCost
        {
            get { return base.EstimatedCost + ExtraFee; }
        }

        // Constructor chaining initializes all common fields in Shipment first.
        public ExpressShipment(string trackingCode, string description, decimal weight,
            decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            _extraFee = 0;
            ExtraFee = extraFee;
        }

        // Print the common information, then the Express-only fee.
        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine("Extra Fee: " + ExtraFee + " EGP");
        }
    }
}

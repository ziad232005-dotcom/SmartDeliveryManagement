using System;

namespace SmartDeliveryManagement
{
    // Shipment is the parent class for all shipment types.
    // The common shipment information and methods are written here once.
    public class Shipment
    {
        // Private fields protect the data from direct changes outside this class.
        private string _trackingCode;
        private string _description;
        private decimal _weight;
        private decimal _deliveryFee;

        // TrackingCode is read-only from outside the class.
        public string TrackingCode
        {
            get { return _trackingCode; }
        }

        // Description can be read and changed.
        // Invalid values are ignored, so the previous valid value stays unchanged.
        public string Description
        {
            get { return _description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _description = value;
                }
            }
        }

        // Weight must be greater than zero.
        // If an invalid value is assigned, the old value is kept.
        public decimal Weight
        {
            get { return _weight; }
            set
            {
                if (value > 0)
                {
                    _weight = value;
                }
            }
        }

        // DeliveryFee can be read from outside, but can only be changed inside Shipment.
        public decimal DeliveryFee
        {
            get { return _deliveryFee; }
            private set
            {
                if (value > 0)
                {
                    _deliveryFee = value;
                }
            }
        }

        // Destination is a DeliveryAddress struct.
        public DeliveryAddress Destination { get; set; }

        // EstimatedCost is calculated when we ask for it.
        // It is virtual because the child classes will calculate their own costs.
        public virtual decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }

        // Constructor 1: receives only TrackingCode and uses the default values.
        // It calls the second constructor using this(...).
        public Shipment(string trackingCode)
            : this(
                trackingCode,
                "Unknown",
                1,
                50,
                new DeliveryAddress("Unknown", "Unknown", 0))
        {
        }

        // Constructor 2: receives all shipment information.
        public Shipment(string trackingCode, string description, decimal weight,
            decimal deliveryFee, DeliveryAddress destination)
        {
            // TrackingCode has no public setter, so it is initialized here.
            // If the received code is invalid, use "Unknown".
            if (string.IsNullOrWhiteSpace(trackingCode))
            {
                _trackingCode = "Unknown";
            }
            else
            {
                _trackingCode = trackingCode;
            }

            // Set valid starting values before using the properties.
            _description = "Unknown";
            _weight = 1;
            _deliveryFee = 50;

            // These properties check the values before saving them.
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        // Update the delivery fee only if the new fee is greater than zero.
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }

        // Prints the common information for every shipment.
        // GetType().Name shows the real child class name when this method is called.
        public virtual void PrintShipment()
        {
            Console.WriteLine(GetType().Name);
            Console.WriteLine("Tracking Code: " + TrackingCode);
            Console.WriteLine("Description: " + Description);
            Console.WriteLine("Weight: " + Weight + " KG");
            Console.WriteLine("Delivery Fee: " + DeliveryFee + " EGP");
            Console.WriteLine("Destination: " + Destination.GetFullAddress());
            Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
        }
    }
}

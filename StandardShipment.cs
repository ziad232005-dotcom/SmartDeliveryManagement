namespace SmartDeliveryManagement
{
    // StandardShipment inherits the common information from Shipment.
    // It does not add any new properties.
    public class StandardShipment : Shipment
    {
        // Constructor chaining: base(...) calls a Shipment constructor.
        public StandardShipment(string trackingCode)
            : base(trackingCode)
        {
        }

        // This constructor sends all common information to the parent constructor.
        public StandardShipment(string trackingCode, string description, decimal weight,
            decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }
    }
}

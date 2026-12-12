using System;

namespace SmartDeliveryManagement
{
    // DeliveryCenter stores shipments and provides ways to search and remove them.
    public class DeliveryCenter
    {
        // The shipment array is private and can store up to 20 shipments.
        private Shipment[] _shipments = new Shipment[20];

        public string CenterName { get; set; }

        // Integer indexer:
        // Get returns the shipment at the requested position.
        // If the index is invalid, it returns null (the default value for a class reference).
        // Set replaces a shipment only when the index is valid.
        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < _shipments.Length)
                {
                    return _shipments[index];
                }

                return null;
            }
            set
            {
                if (index >= 0 && index < _shipments.Length)
                {
                    _shipments[index] = value;
                }
            }
        }

        // String indexer:
        // Searches for the first shipment with the requested TrackingCode.
        // Returns null if there is no match.
        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < _shipments.Length; i++)
                {
                    if (_shipments[i] != null &&
                        _shipments[i].TrackingCode == trackingCode)
                    {
                        return _shipments[i];
                    }
                }

                return null;
            }
        }

        // AddShipment puts the shipment in the first empty position.
        // It returns true when added and false when the array is full.
        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null)
            {
                return false;
            }

            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] == null)
                {
                    _shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }

        // RemoveShipment searches by TrackingCode.
        // If found, it moves the following shipments one position to the left.
        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] != null &&
                    _shipments[i].TrackingCode == trackingCode)
                {
                    // Shift the remaining shipments to fill the empty position.
                    for (int j = i; j < _shipments.Length - 1; j++)
                    {
                        _shipments[j] = _shipments[j + 1];
                    }

                    // The last position becomes empty after shifting.
                    _shipments[_shipments.Length - 1] = null;
                    return true;
                }
            }

            return false;
        }

        // Prints all shipments that are currently stored in the center.
        public void PrintAllShipments()
        {
            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("Delivery Center: " + CenterName);
            Console.WriteLine("========================================");

            bool foundShipment = false;

            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] != null)
                {
                    foundShipment = true;
                    _shipments[i].PrintShipment();
                    Console.WriteLine("----------------------------------------");
                }
            }

            if (!foundShipment)
            {
                Console.WriteLine("No shipments found.");
            }
        }
    }
}

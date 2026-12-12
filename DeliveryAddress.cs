using System;

namespace SmartDeliveryManagement
{
    // This struct represents the delivery address.
    // It stays a struct because the assignment asks us to keep it as a value type.
    public struct DeliveryAddress
    {
        // Address information.
        public string City;
        public string Street;
        public int BuildingNumber;

        // Constructor: gives values to all address fields.
        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        // Returns the address in one readable string.
        // Example: 15 Tahrir Street, Cairo
        public string GetFullAddress()
        {
            return BuildingNumber + " " + Street + ", " + City;
        }
    }
}

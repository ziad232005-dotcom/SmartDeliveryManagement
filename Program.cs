using System;

namespace SmartDeliveryManagement
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Step 1 - Create Delivery Center

            // Create the DeliveryCenter object and read its name.
            DeliveryCenter center = new DeliveryCenter();
            center.CenterName = ReadRequiredText("Enter Delivery Center Name: ");

            #endregion


            #region Step 2 - Create Standard Shipment

            // Read the common shipment information from the user.
            Console.WriteLine();
            Console.WriteLine("Enter Standard Shipment Data");

            string standardCode = ReadRequiredText("Tracking Code: ");
            string standardDescription = ReadRequiredText("Description: ");
            decimal standardWeight = ReadPositiveDecimal("Weight: ");
            decimal standardDeliveryFee = ReadPositiveDecimal("Delivery Fee: ");
            DeliveryAddress standardAddress = ReadDeliveryAddress();

            // Create StandardShipment and add it to the delivery center.
            StandardShipment standardShipment = new StandardShipment(
                standardCode,
                standardDescription,
                standardWeight,
                standardDeliveryFee,
                standardAddress);

            if (center.AddShipment(standardShipment))
            {
                Console.WriteLine("Shipment Added Successfully.");
            }
            else
            {
                Console.WriteLine("Delivery Center is Full.");
            }

            #endregion


            #region Step 3 - Create Express Shipment

            Console.WriteLine();
            Console.WriteLine("Enter Express Shipment Data");

            string expressCode = ReadRequiredText("Tracking Code: ");
            string expressDescription = ReadRequiredText("Description: ");
            decimal expressWeight = ReadPositiveDecimal("Weight: ");
            decimal expressDeliveryFee = ReadPositiveDecimal("Delivery Fee: ");
            DeliveryAddress expressAddress = ReadDeliveryAddress();
            decimal extraFee = ReadNonNegativeDecimal("Extra Fee: ");

            // ExpressShipment inherits the common data from Shipment.
            ExpressShipment expressShipment = new ExpressShipment(
                expressCode,
                expressDescription,
                expressWeight,
                expressDeliveryFee,
                expressAddress,
                extraFee);

            if (center.AddShipment(expressShipment))
            {
                Console.WriteLine("Shipment Added Successfully.");
            }
            else
            {
                Console.WriteLine("Delivery Center is Full.");
            }

            #endregion


            #region Step 4 - Create International Shipment

            Console.WriteLine();
            Console.WriteLine("Enter International Shipment Data");

            string internationalCode = ReadRequiredText("Tracking Code: ");
            string internationalDescription = ReadRequiredText("Description: ");
            decimal internationalWeight = ReadPositiveDecimal("Weight: ");
            decimal internationalDeliveryFee = ReadPositiveDecimal("Delivery Fee: ");
            DeliveryAddress internationalAddress = ReadDeliveryAddress();
            string destinationCountry = ReadRequiredText("Destination Country: ");
            decimal customsFee = ReadNonNegativeDecimal("Customs Fee: ");

            // Create InternationalShipment with its country and customs fee.
            InternationalShipment internationalShipment = new InternationalShipment(
                internationalCode,
                internationalDescription,
                internationalWeight,
                internationalDeliveryFee,
                internationalAddress,
                destinationCountry,
                customsFee);

            if (center.AddShipment(internationalShipment))
            {
                Console.WriteLine("Shipment Added Successfully.");
            }
            else
            {
                Console.WriteLine("Delivery Center is Full.");
            }

            #endregion


            #region Step 5 - Print All Shipments

            // PrintAllShipments uses the private array inside DeliveryCenter.
            center.PrintAllShipments();

            #endregion


            #region Step 6 - Search Using String Indexer

            // The string indexer searches by TrackingCode.
            string searchCode = ReadRequiredText("Enter Tracking Code to Search: ");
            Shipment foundShipment = center[searchCode];

            if (foundShipment != null)
            {
                Console.WriteLine("Shipment found:");
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            #endregion


            #region Step 7 - Remove a Shipment

            // RemoveShipment returns true when the tracking code is found.
            string removeCode = ReadRequiredText("Enter Tracking Code to Remove: ");

            if (center.RemoveShipment(removeCode))
            {
                Console.WriteLine("Shipment Removed Successfully.");
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            #endregion


            #region Step 8 - Print Remaining Shipments

            Console.WriteLine();
            Console.WriteLine("Remaining Shipments");
            center.PrintAllShipments();

            #endregion


            #region Step 9 - Demonstrate Struct Copy

            // DeliveryAddress is a struct, so assigning it copies its values.
            // Changing the copied address does not change the original address.
            DeliveryAddress originalAddress = new DeliveryAddress(
                "Cairo", "Tahrir Street", 15);

            DeliveryAddress copiedAddress = originalAddress;

            copiedAddress.Street = "Makram Ebeid Street";
            copiedAddress.BuildingNumber = 20;

            Console.WriteLine();
            Console.WriteLine("--- Struct Copy Test ---");
            Console.WriteLine("Original Address: " + originalAddress.GetFullAddress());
            Console.WriteLine("Copied Address: " + copiedAddress.GetFullAddress());

            #endregion
        }


        #region Input Methods

        // Reads text and repeats until the user enters a non-empty value.
        // Used for values that must not be null, empty, or whitespace.
        static string ReadRequiredText(string message)
        {
            string value = "";

            while (string.IsNullOrWhiteSpace(value))
            {
                Console.Write(message);
                value = Console.ReadLine() ?? "";

                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("This value cannot be empty. Try again.");
                }
            }

            return value;
        }


        // Reads a decimal number that must be greater than zero.
        // Used for Weight and DeliveryFee.
        static decimal ReadPositiveDecimal(string message)
        {
            decimal value;

            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine() ?? "";

                if (decimal.TryParse(input, out value) && value > 0)
                {
                    return value;
                }

                Console.WriteLine("Please enter a number greater than zero.");
            }
        }


        // Reads a decimal number that can be zero but cannot be negative.
        // Used for ExtraFee and CustomsFee.
        static decimal ReadNonNegativeDecimal(string message)
        {
            decimal value;

            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine() ?? "";

                if (decimal.TryParse(input, out value) && value >= 0)
                {
                    return value;
                }

                Console.WriteLine("Please enter zero or a positive number.");
            }
        }


        // Reads an integer for the building number.
        static int ReadInteger(string message)
        {
            int value;

            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine() ?? "";

                if (int.TryParse(input, out value))
                {
                    return value;
                }

                Console.WriteLine("Please enter a valid integer.");
            }
        }


        // Reads the three address values and returns a DeliveryAddress struct.
        static DeliveryAddress ReadDeliveryAddress()
        {
            Console.WriteLine("Enter Destination Address:");

            string city = ReadRequiredText("City: ");
            string street = ReadRequiredText("Street: ");
            int buildingNumber = ReadInteger("Building Number: ");

            return new DeliveryAddress(city, street, buildingNumber);
        }

        #endregion
    }
}

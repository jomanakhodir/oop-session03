/*
Q1
a) Overloading: same method name with different parameters, usually in the same class.
   Overriding: a child class gives a new implementation to a virtual (or abstract)
   parent method with the same signature, using override.
b) Static binding: the method is chosen at compile time (example: overloading).
   Dynamic binding: the method is chosen at runtime according to the real type
   of the object (example: virtual and override).

Q2
a) A sealed class cannot be inherited.
b) A sealed class stops all inheritance from it. A sealed method is an override
   that child classes cannot override again, but the class can still be inherited.
c) No. sealed ends the chain of overriding, so trying to override it gives a
   compile-time error.
*/

using System;

namespace SmartDeliverySystem
{
    // A value object, so it stays a struct
    public struct DeliveryAddress
    {
        public string City { get; set; }
        public string Street { get; set; }
        public int BuildingNumber { get; set; }

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return $"{BuildingNumber} {Street}, {City}";
        }
    }

    // Parent class
    public class Shipment
    {
        private string trackingCode = "Unknown";
        private string description = "Unknown";
        private decimal weight = 1;
        private decimal deliveryFee = 50;

        public string TrackingCode
        {
            get { return trackingCode; }
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    return;
                trackingCode = value;
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    return;
                description = value;
            }
        }

        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value <= 0)
                    return;
                weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value <= 0)
                    return;
                deliveryFee = value;
            }
        }

        // Composition: every shipment owns exactly one address.
        // It is a struct, so each shipment keeps its own copy.
        public DeliveryAddress Destination { get; set; }

        // virtual: child classes can override it
        public virtual decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }

        public Shipment(string trackingCode, string description, decimal weight,
                        decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        // Constructor overloading: default values
        public Shipment(string trackingCode)
            : this(trackingCode, "Unknown", 1, 50,
                   new DeliveryAddress("Unknown", "Unknown", 1))
        {
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            DeliveryFee = newFee;
        }

        // Method overloading
        public void UpdateWeight(decimal newWeight)
        {
            Weight = newWeight;
        }

        public void UpdateWeight(decimal newWeight, decimal packingWeight)
        {
            if (newWeight > 0 && packingWeight >= 0)
                Weight = newWeight + packingWeight;
        }

        public virtual string GetShipmentType()
        {
            return "Shipment";
        }

        public virtual void PrintShipment()
        {
            PrintBaseInfo();
            Console.WriteLine($"Estimated Cost      : {EstimatedCost} EGP");
        }

        protected void PrintBaseInfo()
        {
            Console.WriteLine(GetShipmentType());
            Console.WriteLine();
            Console.WriteLine($"Tracking Code       : {TrackingCode}");
            Console.WriteLine($"Description         : {Description}");
            Console.WriteLine($"Weight              : {Weight} KG");
            Console.WriteLine($"Delivery Fee        : {DeliveryFee} EGP");
            Console.WriteLine($"Destination         : {Destination.GetFullAddress()}");
        }
    }

    public class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description, decimal weight,
                                decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override string GetShipmentType()
        {
            return "Standard Shipment";
        }

        public override void PrintShipment()
        {
            base.PrintShipment();
        }
    }

    public class ExpressShipment : Shipment
    {
        private decimal extraFee;

        public decimal ExtraFee
        {
            get { return extraFee; }
            set
            {
                if (value < 0)
                    return;
                extraFee = value;
            }
        }

        public override decimal EstimatedCost
        {
            get { return base.EstimatedCost + ExtraFee; }
        }

        public ExpressShipment(string trackingCode, string description, decimal weight,
                               decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        public override string GetShipmentType()
        {
            return "Express Shipment";
        }

        public override void PrintShipment()
        {
            PrintBaseInfo();
            Console.WriteLine($"Extra Fee           : {ExtraFee} EGP");
            Console.WriteLine($"Estimated Cost      : {EstimatedCost} EGP");
        }
    }

    public class InternationalShipment : Shipment
    {
        private string destinationCountry = "Unknown";
        private decimal customsFee;

        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    return;
                destinationCountry = value;
            }
        }

        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value < 0)
                    return;
                customsFee = value;
            }
        }

        public override decimal EstimatedCost
        {
            get { return base.EstimatedCost + CustomsFee; }
        }

        public InternationalShipment(string trackingCode, string description, decimal weight,
                                     decimal deliveryFee, DeliveryAddress destination,
                                     string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public override string GetShipmentType()
        {
            return "International Shipment";
        }

        public override void PrintShipment()
        {
            PrintBaseInfo();
            Console.WriteLine($"Destination Country : {DestinationCountry}");
            Console.WriteLine($"Customs Fee         : {CustomsFee} EGP");
            Console.WriteLine($"Estimated Cost      : {EstimatedCost} EGP");
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs Report: {TrackingCode} to {DestinationCountry}, fee {CustomsFee} EGP");
        }
    }

    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description, decimal weight,
                                             decimal deliveryFee, DeliveryAddress destination,
                                             string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination,
                   destinationCountry, customsFee)
        {
        }

        public override string GetShipmentType()
        {
            return "Priority International Shipment";
        }

        // Sealed method: child classes cannot override it again
        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine($"PRIORITY Customs Report: {TrackingCode} to {DestinationCountry}, fee {CustomsFee} EGP");
        }
    }

    // Sealed class: no class can inherit from it
    public sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingCode, string description, decimal weight,
                                 decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override string GetShipmentType()
        {
            return "Completed Shipment";
        }

        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine("Status              : Completed");
        }
    }

    // Aggregation: the driver is created outside the center and can exist without it
    public class Driver
    {
        public int DriverId { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }

        public Driver(int driverId, string fullName, string phoneNumber)
        {
            DriverId = driverId;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }
    }

    public static class DeliveryHelper
    {
        // Dynamic binding: the real type of the object decides which method runs
        public static void PrintShipmentDetails(Shipment shipment)
        {
            shipment.PrintShipment();
        }
    }

    public class DeliveryCenter
    {
        private Shipment?[] shipments = new Shipment?[20];

        public string CenterName { get; set; }

        public Driver? Driver { get; set; }

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
        }

        public Shipment? this[int index]
        {
            get
            {
                if (index < 0 || index >= shipments.Length)
                    return default;
                return shipments[index];
            }
            set
            {
                if (index >= 0 && index < shipments.Length)
                    shipments[index] = value;
            }
        }

        public Shipment? this[string trackingCode]
        {
            get
            {
                foreach (Shipment? shipment in shipments)
                {
                    if (shipment != null && shipment.TrackingCode == trackingCode)
                        return shipment;
                }
                return default;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i]?.TrackingCode == trackingCode)
                {
                    shipments[i] = null;
                    return true;
                }
            }
            return false;
        }

        public void PrintAllShipments()
        {
            if (Driver != null)
            {
                Console.WriteLine($"Driver : {Driver.FullName}");
                Console.WriteLine("------------------------------------------");
            }

            foreach (Shipment? shipment in shipments)
            {
                if (shipment != null)
                {
                    shipment.PrintShipment();
                    Console.WriteLine("------------------------------------------");
                }
            }
        }
    }

    internal class Program
    {
        static string ReadText(string message)
        {
            while (true)
            {
                Console.Write(message);
                string? input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                    return input.Trim();
                Console.WriteLine("This value is required.");
            }
        }

        static decimal ReadDecimal(string message, bool allowZero = false)
        {
            while (true)
            {
                Console.Write(message);
                if (decimal.TryParse(Console.ReadLine(), out decimal value)
                    && (value > 0 || (allowZero && value == 0)))
                    return value;
                Console.WriteLine("Invalid number, try again.");
            }
        }

        static DeliveryAddress ReadAddress()
        {
            string city = ReadText("City: ");
            string street = ReadText("Street: ");
            int building;
            Console.Write("Building Number: ");
            while (!int.TryParse(Console.ReadLine(), out building) || building <= 0)
                Console.Write("Invalid number, try again: ");
            return new DeliveryAddress(city, street, building);
        }

        static void AddAndReport(DeliveryCenter center, Shipment shipment)
        {
            if (center.AddShipment(shipment))
                Console.WriteLine("Shipment Added Successfully.");
            else
                Console.WriteLine("Delivery center is full.");
        }

        static void PrintTitle(string title)
        {
            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine(title);
            Console.WriteLine("==========================================");
        }

        static void Main()
        {
            DeliveryCenter center = new DeliveryCenter(ReadText("Enter Delivery Center Name: "));

            Console.WriteLine("\n--- Driver ---");
            Driver driver = new Driver(
                (int)ReadDecimal("Driver Id: "),
                ReadText("Full Name: "),
                ReadText("Phone Number: "));
            center.Driver = driver;

            Console.WriteLine("\n--- Standard Shipment ---");
            StandardShipment standard = new StandardShipment(
                ReadText("Tracking Code: "),
                ReadText("Description: "),
                ReadDecimal("Weight (KG): "),
                ReadDecimal("Delivery Fee: "),
                ReadAddress());
            AddAndReport(center, standard);

            Console.WriteLine("\n--- Express Shipment ---");
            ExpressShipment express = new ExpressShipment(
                ReadText("Tracking Code: "),
                ReadText("Description: "),
                ReadDecimal("Weight (KG): "),
                ReadDecimal("Delivery Fee: "),
                ReadAddress(),
                ReadDecimal("Extra Fee: ", true));
            AddAndReport(center, express);

            Console.WriteLine("\n--- International Shipment ---");
            InternationalShipment international = new InternationalShipment(
                ReadText("Tracking Code: "),
                ReadText("Description: "),
                ReadDecimal("Weight (KG): "),
                ReadDecimal("Delivery Fee: "),
                ReadAddress(),
                ReadText("Destination Country: "),
                ReadDecimal("Customs Fee: ", true));
            AddAndReport(center, international);

            PrintTitle($"Delivery Center : {center.CenterName}");
            center.PrintAllShipments();

            Shipment[] mixed = { standard, express, international };

            PrintTitle("Printing Using DeliveryHelper...");
            foreach (Shipment shipment in mixed)
            {
                DeliveryHelper.PrintShipmentDetails(shipment);
                Console.WriteLine($"{shipment.GetShipmentType()} Printed Successfully.\n");
            }

            PrintTitle("Updating Weight...");
            Console.WriteLine($"Original Weight : {standard.Weight} KG");
            standard.UpdateWeight(5);
            Console.WriteLine($"Updated Weight : {standard.Weight} KG");
            standard.UpdateWeight(5, 0.5m);
            Console.WriteLine($"Updated Weight After Packing : {standard.Weight} KG");

            PrintTitle("Printing Using Shipment[]...");
            foreach (Shipment shipment in mixed)
            {
                shipment.PrintShipment();
                Console.WriteLine();
            }

            PrintTitle("Sealed Class and Sealed Method");
            CompletedShipment completed = new CompletedShipment(
                "SH004", "Books", 1, 40, new DeliveryAddress("Cairo", "Tahrir Street", 15));
            completed.PrintShipment();
            // class Test : CompletedShipment { }   // Error: CompletedShipment is sealed

            InternationalShipment priority = new PriorityInternationalShipment(
                "SH005", "Camera", 2, 90, new DeliveryAddress("Berlin", "Main Street", 3),
                "Germany", 70);
            Console.WriteLine();
            priority.GenerateCustomsReport();
            // A child of PriorityInternationalShipment cannot override
            // GenerateCustomsReport() because it is sealed.

            string searchCode = ReadText("\nEnter Tracking Code to Search: ");
            Shipment? found = center[searchCode];
            if (found != null)
                found.PrintShipment();
            else
                Console.WriteLine("Shipment Not Found.");

            string removeCode = ReadText("\nEnter Tracking Code to Remove: ");
            if (center.RemoveShipment(removeCode))
                Console.WriteLine("Shipment Removed Successfully.");
            else
                Console.WriteLine("Shipment Not Found.");

            PrintTitle("Remaining Shipments");
            center.PrintAllShipments();

            Console.WriteLine("\n--- Struct Copy Test ---");
            DeliveryAddress original = new DeliveryAddress("Cairo", "Tahrir Street", 15);
            DeliveryAddress copy = original;
            copy.Street = "Makram Ebeid Street";
            copy.BuildingNumber = 20;
            Console.WriteLine($"Original Address: {original.GetFullAddress()}");
            Console.WriteLine($"Copied Address: {copy.GetFullAddress()}");
        }
    }
}
using System.ComponentModel;
using System.Runtime.Intrinsics.X86;

namespace C48_G01_OOP01
{
    public struct DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;
        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }
        public string GetFullAddress()
        {
            return $"{BuildingNumber}, {Street}, {City}";
        }
    }

    public struct Shipment
    {
        private string trackingCode;
        private string description;
        private double weight;
        private decimal deliveryFee;
        private DeliveryAddress destination;

       
        public string TrackingCode
        {
            get
            {
                return trackingCode;
            }


            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    trackingCode = value;
                }
            }

        }
        public string Description
        {
            get
            {
                return description;
            }

            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    description = value;
                }
            }
        }
        public double Weight
        {
            get
            {
                return weight;
            }
            set
            {
                if(value > 0)
                {
                    weight = value;
                }
            }

        }
        public decimal DeliveryFee
        {
            get
            {
                return deliveryFee;
            }
            private set
            {
                if(value > 0)
                {
                    deliveryFee = value;
                }
            }
        }
        public decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + ((decimal)Weight * 5);
            }
        }
        public DeliveryAddress Destination
        {
            get
            {
                return destination;
            }

            set
            {
                destination = value;
            }
        }
        public Shipment(string trackingCode)
        {
            TrackingCode = trackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            Destination = new DeliveryAddress("Unknown", "Unknown", 0);
        }
        public Shipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }
        public void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
        }
    }
    public struct DeliveryCenter
    {
        private Shipment[] shipments;

        public DeliveryCenter()
        {
            shipments = new Shipment[10];
        }

        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length)
                {
                    return shipments[index];
                }

                return default;
            }

            set
            {
                if (index >= 0 && index < shipments.Length)
                {
                    shipments[index] = value;
                }
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                foreach (Shipment shipment in shipments)
                {
                    if (shipment.TrackingCode == trackingCode)
                    {
                        return shipment;
                    }
                }

                return default;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(shipments[i].TrackingCode))
                {
                    shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            //q1

            //A_ When a DeliveryAddress is copied, a new independent copy is created. Modifying the copied variable does not affect the original variable.


            //B_ When a Customer is copied, both variables refer to the same object.Modifying the object through one variable also affects the other variable


            //q2  A_
            //Fields are public.
            //No validation for values.
            //Data is not protected from direct modification

            /*B_ Solution:

                 Use private fields.
                 Use public properties.
                 Validate values inside set.
                 Protect the object's data.
            */

            //Q3
            DeliveryAddress obj1 =new DeliveryAddress("Cairo", "Tahrir", 10);
            DeliveryAddress obj2 = obj1;
            obj2.City = "Alex";
            Console.WriteLine($"Address 1:\n{obj1.GetFullAddress()}");
            Console.WriteLine($"Address 2:\n{obj2.GetFullAddress()}");


            DeliveryCenter center = new DeliveryCenter();

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"\n--- Shipment {i + 1} ---");

                Console.Write("Enter Tracking Code: ");
                string trackingCode = Console.ReadLine();

                Console.Write("Enter Description: ");
                string description = Console.ReadLine();

                Console.Write("Enter Weight: ");
                double weight = double.Parse(Console.ReadLine());

                Console.Write("Enter Delivery Fee: ");
                decimal deliveryFee = decimal.Parse(Console.ReadLine());

                Console.Write("Enter City: ");
                string city = Console.ReadLine();

                Console.Write("Enter Street: ");
                string street = Console.ReadLine();

                Console.Write("Enter Building Number: ");
                int buildingNumber = int.Parse(Console.ReadLine());

                DeliveryAddress address =
                    new DeliveryAddress(city, street, buildingNumber);


                Shipment shipment = new Shipment(
                    trackingCode,
                    description,
                    weight,
                    deliveryFee,
                    address);


                bool added = center.AddShipment(shipment);

                if (added)
                {
                    Console.WriteLine("Shipment added successfully.");
                }
                else
                {
                    Console.WriteLine("Delivery center is full.");
                }
            }

            Console.WriteLine("\n All Shipments ");

            for (int i = 0; i < 3; i++)
            {
                Shipment shipment = center[i];

                Console.WriteLine($"\n Shipment {i + 1} ");

                if (!string.IsNullOrWhiteSpace(shipment.TrackingCode))
                {
                    shipment.PrintShipment();
                }
            }


            Console.Write("\nEnter Tracking Code to search: ");
            string searchCode = Console.ReadLine();


            Shipment searchedShipment = center[searchCode];


            if (!string.IsNullOrWhiteSpace(searchedShipment.TrackingCode))
            {
                Console.WriteLine("\n Shipment Found ");
                searchedShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }


            Console.WriteLine("\n===== DeliveryAddress Copy Test =====");

            DeliveryAddress address1 =
                new DeliveryAddress("Cairo", "Tahrir", 10);

            DeliveryAddress address2 = address1;

            address2.City = "Alexandria";

            Console.WriteLine($"Original Address: {address1.GetFullAddress()}");
            Console.WriteLine($"Copied Address: {address2.GetFullAddress()}");

        }
    }
}
